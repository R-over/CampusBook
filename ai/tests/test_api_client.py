import unittest
from datetime import datetime, timezone
from unittest.mock import Mock, patch

import requests

from src.api_client import CampusBookApiError, CampusBookClient
from src.config import Settings


def response(status_code=200, data=None):
    result = Mock()
    result.status_code = status_code
    result.json.return_value = data
    return result


class CampusBookClientTests(unittest.TestCase):
    def setUp(self):
        settings = Settings(
            api_base_url="http://localhost:5282",
            api_timeout=10,
            ollama_base_url="http://localhost:11434",
            ollama_model="qwen3:8b",
        )
        self.client = CampusBookClient(settings)
        patcher = patch("src.api_client.requests.request")
        self.request = patcher.start()
        self.addCleanup(patcher.stop)

    def login(self):
        self.request.return_value = response(
            data={"token": "test-token", "nom": "Test"}
        )
        self.client.login("test@example.com", "test-password")
        self.request.reset_mock()

    def test_login(self):
        self.request.return_value = response(
            data={"token": "test-token", "nom": "Test"}
        )
        user = self.client.login("test@example.com", "test-password")
        self.assertEqual(user, {"nom": "Test"})
        self.assertTrue(self.client.is_authenticated)
        self.request.assert_called_once_with(
            "POST",
            "http://localhost:5282/api/auth/login",
            headers={"Accept": "application/json"},
            timeout=10,
            allow_redirects=False,
            json={"email": "test@example.com", "motDePasse": "test-password"},
        )

    def test_login_rejected(self):
        self.request.return_value = response(401)
        with self.assertRaises(CampusBookApiError) as error:
            self.client.login("test@example.com", "wrong-password")
        self.assertEqual(error.exception.status_code, 401)
        self.assertFalse(self.client.is_authenticated)

    def test_search_resources(self):
        self.login()
        self.request.return_value = response(data=[{"id": 1}])
        result = self.client.search_resources(" Salle ", 2, 30)
        self.assertEqual(result, [{"id": 1}])
        self.request.assert_called_once_with(
            "GET",
            "http://localhost:5282/api/ressources",
            headers={
                "Accept": "application/json",
                "Authorization": "Bearer test-token",
            },
            timeout=10,
            allow_redirects=False,
            params={"recherche": "Salle", "categorieId": 2, "capaciteMin": 30},
        )

    def test_requires_login(self):
        with self.assertRaises(CampusBookApiError):
            self.client.get_categories()
        self.request.assert_not_called()

    def test_expired_token(self):
        self.login()
        self.request.return_value = response(401)
        with self.assertRaises(CampusBookApiError) as error:
            self.client.get_current_user()
        self.assertEqual(error.exception.status_code, 401)
        self.assertFalse(self.client.is_authenticated)

    def test_forbidden(self):
        self.login()
        self.request.return_value = response(403)
        with self.assertRaises(CampusBookApiError) as error:
            self.client.get_resource(1)
        self.assertEqual(error.exception.status_code, 403)
        self.assertTrue(self.client.is_authenticated)

    def test_availability(self):
        self.login()
        self.request.return_value = response(data={"disponible": True})
        start = datetime(2027, 2, 1, 9, tzinfo=timezone.utc)
        end = datetime(2027, 2, 1, 11, tzinfo=timezone.utc)
        self.assertEqual(
            self.client.check_availability(1, start, end), {"disponible": True}
        )
        self.assertEqual(
            self.request.call_args.args[1],
            "http://localhost:5282/api/ressources/1/disponibilite",
        )
        self.assertEqual(
            self.request.call_args.kwargs["params"],
            {"dateDebut": start.isoformat(), "dateFin": end.isoformat()},
        )

    def test_availability_requires_timezone(self):
        start = datetime(2027, 2, 1, 9)
        end = datetime(2027, 2, 1, 11)
        with self.assertRaises(ValueError):
            self.client.check_availability(1, start, end)
        self.request.assert_not_called()

    def test_timeout(self):
        self.login()
        self.request.side_effect = requests.Timeout()
        with self.assertRaises(CampusBookApiError):
            self.client.get_categories()

    def test_invalid_json(self):
        self.login()
        self.request.return_value = response()
        self.request.return_value.json.side_effect = ValueError()
        with self.assertRaises(CampusBookApiError):
            self.client.get_categories()
