import { describe, it, expect } from 'vitest'
import { extractBody } from '../content/content'

describe('extractBody', () => {
  it('parses valid JSON string', () => {
    const result = extractBody('{"code":0,"data":[]}')
    expect(result).toEqual({ code: 0, data: [] })
  })

  it('returns truncated string for non-JSON', () => {
    const result = extractBody('plain text response')
    expect(result).toBe('plain text response')
  })

  it('truncates long non-JSON strings to 200 chars', () => {
    const long = 'x'.repeat(300)
    const result = extractBody(long)
    expect(typeof result).toBe('string')
    expect((result as string).length).toBeLessThanOrEqual(200)
  })

  it('returns null for empty string', () => {
    const result = extractBody('')
    expect(result).toBeNull()
  })
})

describe('extractBody integration', () => {
  it('returns parsed object that would be sent in message', () => {
    const body = extractBody('{"code":200,"list":[1,2,3]}')
    // Simulate what would be sent in REQUEST_CAPTURED entry
    const entry = { url: '/api/test', method: 'GET', status: 200, response_body: body }
    expect(entry.response_body).toEqual({ code: 200, list: [1, 2, 3] })
  })

  it('returns null for empty response body', () => {
    const body = extractBody('')
    expect(body).toBeNull()
  })
})
