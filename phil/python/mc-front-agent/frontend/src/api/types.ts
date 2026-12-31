export interface KnowledgeResponse {
  id: string
  symptom: string
  cause: string
  solution: string
  tags: string[]
  created_by: string
  created_at: string
  updated_at: string
}

export interface KnowledgeListResponse {
  items: KnowledgeResponse[]
  total: number
  page: number
  page_size: number
}

export interface KnowledgeCreate {
  symptom: string
  cause: string
  solution: string
  tags: string[]
  created_by?: string
}

export interface KnowledgeUpdate {
  symptom?: string
  cause?: string
  solution?: string
  tags?: string[]
}

export interface TagsResponse {
  tags: string[]
}

export interface MatchedEntry {
  id: string
  symptom: string
  cause: string
  solution: string
  tags: string[]
}

export interface SessionListItem {
  id: string
  page_url: string
  description: string | null
  diagnosis: Record<string, unknown>
  created_at: string
}

export interface SessionListResponse {
  items: SessionListItem[]
  total: number
  page: number
  page_size: number
}

export interface ChatMessageOut {
  id: string
  role: 'user' | 'assistant'
  content: string
  created_at: string
}

export interface RequestSnapshot {
  url: string
  method: string
  status: number
  response_body: unknown
}

export interface SessionDetail {
  id: string
  page_url: string
  description: string | null
  requests_snapshot: RequestSnapshot[]
  matched_entries: string[]
  diagnosis: {
    diagnosis?: string
    suggestions?: string[]
    [key: string]: unknown
  }
  created_at: string
  messages: ChatMessageOut[]
}

export interface SessionCreateResponse {
  id: string
  created_at: string
}

export interface DocumentOut {
  id: string
  filename: string
  mime: string
  chunk_count: number
  status: string
  error: string | null
  created_at: string
}

export interface DocumentListResponse {
  items: DocumentOut[]
  total: number
  page: number
  page_size: number
}

export interface DocumentDetail {
  id: string
  filename: string
  mime: string
  chunk_count: number
  status: string
  error: string | null
  created_at: string
  content: string
  editable: boolean
}

export interface Citation {
  type: 'document' | 'knowledge'
  source: string
  content: string
  score: number
  rerank_score: number
}

export interface ToolCall {
  call_id: string
  tool_name: string
  args: Record<string, unknown>
  retry?: boolean
}

export interface ToolResult {
  call_id: string
  tool_name: string
  status: 'ok' | 'error'
  result?: unknown
  error?: string
  duration_ms: number
}

export interface StreamError {
  code: string
  message: string
}
