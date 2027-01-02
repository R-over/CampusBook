import os
from dataclasses import dataclass
from pathlib import Path

from dotenv import load_dotenv


@dataclass(frozen=True)
class Settings:
    api_base_url: str
    api_timeout: float
    ollama_base_url: str
    ollama_model: str


def load_settings() -> Settings:
    env_file = Path(__file__).resolve().parents[1] / ".env"
    load_dotenv(env_file, override=False)

    timeout = float(os.getenv("CAMPUSBOOK_API_TIMEOUT", "10"))
    if timeout <= 0:
        raise ValueError("CAMPUSBOOK_API_TIMEOUT doit etre positif.")

    return Settings(
        api_base_url=os.getenv(
            "CAMPUSBOOK_API_URL", "http://localhost:5282"
        ).rstrip("/"),
        api_timeout=timeout,
        ollama_base_url=os.getenv(
            "OLLAMA_BASE_URL", "http://localhost:11434"
        ).rstrip("/"),
        ollama_model=os.getenv("OLLAMA_MODEL", "qwen3:8b"),
    )
