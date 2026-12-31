import hashlib
import textwrap

import anthropic
import chromadb
import tiktoken
from chromadb.utils.embedding_functions import DefaultEmbeddingFunction

from app.core.config import settings
from app.schemas.crawler import ArticleDetail

CHUNK_SIZE = 512
CHUNK_OVERLAP = 64

_embed_fn = DefaultEmbeddingFunction()


def _llm_client() -> anthropic.Anthropic:
    return anthropic.Anthropic(
        api_key=settings.ANTHROPIC_API_KEY,
        base_url=settings.ANTHROPIC_BASE_URL,
    )


def _chroma() -> chromadb.Collection:
    client = chromadb.PersistentClient(path=settings.CHROMA_PATH)
    return client.get_or_create_collection(
        settings.CHROMA_COLLECTION,
        embedding_function=_embed_fn,
    )


def _chunk(text: str) -> list[str]:
    enc = tiktoken.get_encoding("cl100k_base")
    tokens = enc.encode(text)
    chunks = []
    start = 0
    while start < len(tokens):
        end = min(start + CHUNK_SIZE, len(tokens))
        chunks.append(enc.decode(tokens[start:end]))
        start += CHUNK_SIZE - CHUNK_OVERLAP
    return chunks


def ingest(articles: list[ArticleDetail]) -> int:
    """将文章列表分块后写入 Chroma（embedding 由本地模型完成），返回写入的 chunk 总数。"""
    collection = _chroma()

    ids, documents, metadatas = [], [], []
    for article in articles:
        if not article.content:
            continue
        for i, chunk in enumerate(_chunk(article.content)):
            uid = hashlib.md5(f"{article.url}#{i}".encode()).hexdigest()
            ids.append(uid)
            documents.append(chunk)
            metadatas.append({
                "title": article.title,
                "url": article.url,
                "tags": ",".join(article.tags),
                "chunk_index": i,
            })

    if ids:
        collection.upsert(ids=ids, documents=documents, metadatas=metadatas)

    return len(ids)


def query(question: str, top_k: int = 5) -> str:
    """向量检索相关 chunk，组装 prompt，调用 Claude 返回答案。"""
    collection = _chroma()

    results = collection.query(query_texts=[question], n_results=top_k)
    docs = results.get("documents", [[]])[0]
    metas = results.get("metadatas", [[]])[0]

    if not docs:
        return "知识库中暂无相关内容。"

    context = "\n\n---\n\n".join(
        f"[{m['title']}]({m['url']})\n{doc}"
        for doc, m in zip(docs, metas)
    )
    prompt = textwrap.dedent(f"""
        你是一个前端技术助手，请根据以下参考资料回答问题。
        如果资料中没有相关信息，请直接说"资料中未涉及"，不要编造内容。

        参考资料：
        {context}

        问题：{question}
    """).strip()

    client = _llm_client()
    message = client.messages.create(
        model=settings.ANTHROPIC_MODEL,
        max_tokens=1024,
        messages=[{"role": "user", "content": prompt}],
    )
    return message.content[0].text
