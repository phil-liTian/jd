;(() => {
  function extractBody(text: string): unknown {
    if (!text) return null
    try {
      return JSON.parse(text)
    } catch {
      return text.slice(0, 200)
    }
  }

  function dispatch(entry: unknown) {
    window.dispatchEvent(new CustomEvent('__mc_request', { detail: entry }))
  }

  // XHR interception
  const originalOpen = XMLHttpRequest.prototype.open
  const originalSend = XMLHttpRequest.prototype.send

  XMLHttpRequest.prototype.open = function (
    method: string,
    url: string | URL,
    async?: boolean,
    user?: string | null,
    password?: string | null,
  ) {
    ;(this as XMLHttpRequest & { _method: string; _url: string })._method = method
    ;(this as XMLHttpRequest & { _method: string; _url: string })._url =
      url instanceof URL ? url.href : url
    return originalOpen.call(this, method, url, async ?? true, user, password)
  }

  XMLHttpRequest.prototype.send = function (...args) {
    this.addEventListener('load', () => {
      const self = this as XMLHttpRequest & { _method: string; _url: string }
      dispatch({
        url: self._url,
        method: self._method,
        status: self.status,
        response_body: extractBody(self.responseText),
      })
    }, { once: true })
    return originalSend.apply(this, args as Parameters<typeof originalSend>)
  }

  // Fetch interception
  const originalFetch = window.fetch
  window.fetch = async function (input: RequestInfo | URL, init?: RequestInit) {
    const response = await originalFetch(input, init)
    const url =
      typeof input === 'string'
        ? input
        : input instanceof URL
          ? input.href
          : (input as Request).url
    const method = (
      init?.method ??
      (input instanceof Request ? input.method : 'GET')
    ).toUpperCase()

    response.clone().text().then((text) => {
      dispatch({ url, method, status: response.status, response_body: extractBody(text) })
    }).catch(() => {
      dispatch({ url, method, status: response.status, response_body: null })
    })

    return response
  }
})()
