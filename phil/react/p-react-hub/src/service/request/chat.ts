import { request } from './index'

export interface ChatRequest {
  message: string
}

export interface ChatResponse {
  message: string
}

export const requestChat = (message: string): Promise<ChatResponse> => {
  return request({
    url: '/chat',
    method: 'post',
    data: { message }
  })
}