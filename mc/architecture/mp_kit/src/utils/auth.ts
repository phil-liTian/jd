const COOKIE_KEY = 'mp_session'

function getCookie(name: string): string | null {
  const match = document.cookie.match(new RegExp('(?:^|; )' + name + '=([^;]*)'))
  return match ? decodeURIComponent(match[1]) : null
}

export function getToken(): string | null {
  return getCookie(COOKIE_KEY)
}

// Cookie is written by the server; kept for interface compatibility.
export function setToken(_token: string): void {}

export function removeToken(): void {
  document.cookie = `${COOKIE_KEY}=; path=/; max-age=0`
}
