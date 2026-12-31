export async function getCookie(url: string, data: Record<string, any>) {
  try {
    const response = await fetch(url, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });

    const setCookieHeader = response.headers.getSetCookie();

    if (setCookieHeader) {
      return parseCookies(setCookieHeader);
    }
    console.log("setCookieHeader", setCookieHeader);
  } catch (error) {
    console.error("获取YAPI登录cookie失败:", error);
    return null;
  }
}

function parseCookies(cookies: Array<string>): Record<string, string> {
  const cookieRecord: Record<string, string> = {};
  cookies.forEach((cookie) => {
    // 提取键值对部分（去掉 Path、HttpOnly 等属性）
    const keyValuePart = cookie.split(";")[0];
    // 分割键和值
    const [key, value] = keyValuePart.split("=");
    // 存入对象
    if (key && value) {
      cookieRecord[key.trim()] = value.trim();
    }
  });
  return cookieRecord;
}

export function formatCookies(
  cookies: Record<string, string> | undefined
): string {
  if (!cookies) return "";
  return Object.entries(cookies)
    .map(([key, value]) => `${key}=${value}`)
    .join("; ");
}
