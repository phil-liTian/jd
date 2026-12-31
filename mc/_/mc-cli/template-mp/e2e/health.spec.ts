import { test, expect } from '@playwright/test';

test('health 页加载并点击搜索展示结果', async ({ page }) => {
  await page.goto('/health');

  await expect(page.getByRole('heading', { name: '健康检测' })).toBeVisible();

  const searchBtn = page.getByTestId('search-btn');
  await searchBtn.click();

  await expect(page.getByTestId('result')).toHaveText('搜索结果：phil');
});
