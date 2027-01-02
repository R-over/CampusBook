import os
import unittest
from unittest.mock import patch

from src.config import load_settings


class SettingsTests(unittest.TestCase):
    @patch("src.config.load_dotenv")
    def test_defaults(self, _):
        with patch.dict(os.environ, {}, clear=True):
            settings = load_settings()

        self.assertEqual(settings.api_base_url, "http://localhost:5282")
        self.assertEqual(settings.api_timeout, 10)
        self.assertEqual(settings.ollama_base_url, "http://localhost:11434")
        self.assertEqual(settings.ollama_model, "qwen3:8b")

    @patch("src.config.load_dotenv")
    def test_environment_overrides(self, _):
        with patch.dict(
            os.environ,
            {
                "CAMPUSBOOK_API_URL": "http://backend:8080/",
                "CAMPUSBOOK_API_TIMEOUT": "15",
                "OLLAMA_BASE_URL": "http://ollama:11434/",
                "OLLAMA_MODEL": "qwen3:14b",
            },
            clear=True,
        ):
            settings = load_settings()

        self.assertEqual(settings.api_base_url, "http://backend:8080")
        self.assertEqual(settings.api_timeout, 15)
        self.assertEqual(settings.ollama_base_url, "http://ollama:11434")
        self.assertEqual(settings.ollama_model, "qwen3:14b")

    @patch("src.config.load_dotenv")
    def test_invalid_timeout(self, _):
        with patch.dict(
            os.environ, {"CAMPUSBOOK_API_TIMEOUT": "0"}, clear=True
        ):
            with self.assertRaises(ValueError):
                load_settings()
