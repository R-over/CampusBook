from datetime import datetime
from typing import Any

import requests

from .config import Settings


class CampusBookApiError(RuntimeError):
    def __init__(self, message: str, status_code: int | None = None):
        super().__init__(message)
        self.status_code = status_code


class CampusBookClient:
    def __init__(self, settings: Settings):
        self.settings = settings
        self._token: str | None = None

    def login(self, email: str, password: str) -> dict[str, Any]:
        self.logout()
        data = self._request(
            "POST",
            "/api/auth/login",
            authenticated=False,
            json={"email": email, "motDePasse": password},
        )
        if not isinstance(data, dict) or not isinstance(data.get("token"), str):
            raise CampusBookApiError("Reponse de connexion invalide.")
        if not data["token"]:
            raise CampusBookApiError("Jeton de connexion manquant.")

        self._token = data["token"]
        return {key: value for key, value in data.items() if key != "token"}

    def logout(self) -> None:
        self._token = None

    @property
    def is_authenticated(self) -> bool:
        return self._token is not None

    def get_current_user(self) -> dict[str, Any]:
        return self._request("GET", "/api/auth/me")

    def get_categories(self) -> list[dict[str, Any]]:
        return self._request("GET", "/api/categories")

    def search_resources(
        self,
        search: str | None = None,
        category_id: int | None = None,
        min_capacity: int | None = None,
    ) -> list[dict[str, Any]]:
        params = {}
        if search and search.strip():
            params["recherche"] = search.strip()
        if category_id is not None:
            params["categorieId"] = category_id
        if min_capacity is not None:
            params["capaciteMin"] = min_capacity

        return self._request("GET", "/api/ressources", params=params)

    def get_resource(self, resource_id: int) -> dict[str, Any]:
        return self._request("GET", f"/api/ressources/{resource_id:d}")

    def check_availability(
        self, resource_id: int, start: datetime, end: datetime
    ) -> dict[str, Any]:
        if start.utcoffset() is None or end.utcoffset() is None:
            raise ValueError("Les dates doivent preciser un fuseau horaire.")
        if end <= start:
            raise ValueError("La date de fin doit suivre la date de debut.")

        return self._request(
            "GET",
            f"/api/ressources/{resource_id:d}/disponibilite",
            params={"dateDebut": start.isoformat(), "dateFin": end.isoformat()},
        )

    def _request(
        self, method: str, path: str, authenticated: bool = True, **kwargs
    ) -> Any:
        headers = {"Accept": "application/json"}
        if authenticated:
            if not self._token:
                raise CampusBookApiError("Connexion requise.", 401)
            headers["Authorization"] = f"Bearer {self._token}"

        try:
            response = requests.request(
                method,
                self.settings.api_base_url + path,
                headers=headers,
                timeout=self.settings.api_timeout,
                allow_redirects=False,
                **kwargs,
            )
        except requests.Timeout as exc:
            raise CampusBookApiError("Delai de reponse du serveur depasse.") from exc
        except requests.RequestException as exc:
            raise CampusBookApiError("Impossible de joindre CampusBook.") from exc

        if response.status_code == 401:
            self.logout()
            message = "Session expiree. Reconnectez-vous." if authenticated else (
                "Identifiants incorrects."
            )
            raise CampusBookApiError(message, 401)

        if not 200 <= response.status_code < 300:
            messages = {
                400: "Requete invalide.",
                403: "Acces refuse.",
                404: "Ressource introuvable.",
                409: "Conflit avec les donnees existantes.",
            }
            message = messages.get(
                response.status_code, "Erreur de communication avec CampusBook."
            )
            raise CampusBookApiError(message, response.status_code)

        try:
            return response.json()
        except ValueError as exc:
            raise CampusBookApiError("Reponse JSON invalide.") from exc
