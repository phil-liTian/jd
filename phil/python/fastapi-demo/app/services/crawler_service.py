from datetime import datetime, timezone

from bs4 import BeautifulSoup
from playwright.sync_api import Page, sync_playwright

from app.schemas.crawler import ArticleDetail, CrawlResult

BASE_URL = "https://starchase.xyz"

# 侧边栏底部独立子页面
SUB_PAGES = [
    ("ai-coding.html", "AI Coding 实践"),
    ("knowledge.html", "前端知识库"),
    ("java.html", "Java 视角"),
    ("python.html", "Python 视角"),
    ("pitfalls.html", "React 踩坑指南"),
    ("tools.html", "开发小工具"),
    ("deployment.html", "服务器部署指南"),
]


def _collect_nav_items(page: Page, url: str, page_group: str) -> list[dict]:
    page.goto(url, wait_until="networkidle", timeout=30000)
    soup = BeautifulSoup(page.content(), "lxml")

    items = []
    for group in soup.select(".nav-group"):
        group_label = group.select_one(".nav-group-label")
        group_name = group_label.get_text(strip=True) if group_label else page_group
        for item in group.select(".nav-item[data-id]"):
            items.append({
                "data_id": item["data-id"],
                "title": item.get_text(strip=True),
                "group": group_name,
                "page_url": url,
            })

    # 无 nav-group 的子页面（扁平导航）
    if not items:
        for item in soup.select(".nav-item[data-id]"):
            items.append({
                "data_id": item["data-id"],
                "title": item.get_text(strip=True),
                "group": page_group,
                "page_url": url,
            })

    return items


def _fetch_topic(page: Page, item: dict) -> ArticleDetail:
    try:
        page.click(f'.nav-item[data-id="{item["data_id"]}"]')
        # 等待该项被标记为 active，确认 JS 已完成内容切换
        page.wait_for_selector(f'.nav-item.active[data-id="{item["data_id"]}"]', timeout=5000)
        soup = BeautifulSoup(page.content(), "lxml")

        # 所有文章都渲染在 DOM 里，通过 #article-{data-id} 定位当前项
        content_el = (
            soup.select_one(f'#article-{item["data_id"]}')
            or soup.select_one(".article.active")
            or soup.select_one("#demo-panel")
        )
        code_el = soup.select_one("#code-panel")

        content_text = content_el.get_text(separator="\n", strip=True) if content_el else ""
        code_text = code_el.get_text(separator="\n", strip=True) if code_el else ""
        content = "\n\n".join(filter(None, [content_text, code_text]))

        return ArticleDetail(
            title=item["title"],
            url=f"{item['page_url']}#id={item['data_id']}",
            summary=item["group"],
            tags=[item["group"]],
            content=content[:5000],
        )
    except Exception:
        return ArticleDetail(
            title=item["title"],
            url=f"{item['page_url']}#id={item['data_id']}",
            summary=item["group"],
            tags=[item["group"]],
        )


def run_crawl() -> CrawlResult:
    articles: list[ArticleDetail] = []

    with sync_playwright() as pw:
        browser = pw.chromium.launch(headless=True)
        page = browser.new_page()
        try:
            # 主页 p-react topics
            main_items = _collect_nav_items(page, BASE_URL + "/", "p-react")
            for item in main_items:
                articles.append(_fetch_topic(page, item))

            # 各子页面
            for path, label in SUB_PAGES:
                url = f"{BASE_URL}/{path}"
                sub_items = _collect_nav_items(page, url, label)
                for item in sub_items:
                    articles.append(_fetch_topic(page, item))
        finally:
            browser.close()

    return CrawlResult(
        total=len(articles),
        articles=articles,
        crawled_at=datetime.now(timezone.utc).isoformat(),
    )
