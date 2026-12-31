from pydantic_settings import BaseSettings


class Settings(BaseSettings):
    # LLM
    anthropic_auth_token: str
    anthropic_base_url: str = "https://codingplan.mallcoo.cn"
    llm_model: str = "glm-5.2"

    # Dify
    dify_base_url: str
    dify_api_key: str
    dify_dataset_id: str

    # MongoDB
    mongo_url: str = "mongodb://localhost:27017"
    mongo_db: str = "mc-troubleshooter"

    # 应用
    app_version: str = "0.1.0"

    # Agent
    max_rounds: int = 5

    class Config:
        env_file = ".env"
        case_sensitive = False


settings = Settings()
