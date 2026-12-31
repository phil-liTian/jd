from dataclasses import dataclass

import httpx

from app.core.config import settings


@dataclass
class Chunk:
    text: str
    score: float
    metadata: dict


class DifyClient:
    def __init__(
        self,
        base_url: str | None = None,
        api_key: str | None = None,
        dataset_id: str | None = None,
    ):
        self.base_url = base_url or settings.dify_base_url
        self.api_key = api_key or settings.dify_api_key
        self.dataset_id = dataset_id or settings.dify_dataset_id
        self.client = httpx.AsyncClient(timeout=10.0)

    async def search(self, query: str, top_k: int = 5) -> list[Chunk]:
        url = f"{self.base_url}/datasets/{self.dataset_id}/retrieve"
        headers = {"Authorization": f"Bearer {self.api_key}"}
        body = {
            "query": query,
            "retrieve_strategy": "semantic_search",
            "top_k": top_k,
        }
        resp = await self.client.post(url, headers=headers, json=body)
        resp.raise_for_status()
        data = resp.json()
        records = data.get("records", [])
        return [
            Chunk(
                text=r.get("segment", {}).get("content", ""),
                score=float(r.get("score", 0.0)),
                metadata={
                    "document_name": r.get("document", {}).get("name", ""),
                    "segment_id": r.get("segment", {}).get("id", ""),
                },
            )
            for r in records
        ]


dify_client = DifyClient()
