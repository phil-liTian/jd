import { ChatDeepSeek } from '@langchain/deepseek'
import { HumanMessage, SystemMessage } from 'langchain'
import { rawMDContent, rawMCMDContent } from '../utils/knowledge-parser'

export interface ChatMessage {
  role: 'user' | 'assistant'
  content: string
  timestamp: Date
}

export interface ChatResponse {
  message: string
  // relevantSections?: string[]
  // confidence: number
}

/**
 * 简易对话机器人
 * @description 基于 DeepSeek 的私有助理，支持知识库问答与多轮对话
 * @author phil
 */
export class ChatBot {
  private llm: ChatDeepSeek
  private conversationHistory: ChatMessage[] = []

  constructor() {
    this.llm = new ChatDeepSeek({
      modelName: 'deepseek-chat',
      temperature: 0.7,
      apiKey: 'sk-d1e367c4afa046e39bb3aa7a8e4189a9',
      streaming: false,
    })

   
  }

  /**
   * 处理用户消息并生成回复
   */
  async processMessage(userMessage: string): Promise<ChatResponse> {
    try {
      // 记录用户消息
      this.conversationHistory.push({
        role: 'user',
        content: userMessage,
        timestamp: new Date(),
      })

      // 查找相关知识
      const relevantSections = rawMDContent.concat(rawMCMDContent)

      // 构建系统提示
      const systemPrompt = this.buildSystemPrompt(relevantSections)

      // 构建消息历史
      const messages = [
        new SystemMessage(systemPrompt),
        new HumanMessage(userMessage)
        // ...this.conversationHistory.map((msg) =>
        //   msg.role === 'user'
        //     ? new HumanMessage(msg.content)
        //     : new SystemMessage(msg.content)
        // ),
      ]

      // 调用LLM生成回复
      const response = await this.llm.invoke(messages)
      const assistantMessage = response.content as string

      // 记录助手回复
      this.conversationHistory.push({
        role: 'assistant',
        content: assistantMessage,
        timestamp: new Date(),
      })

      return {
        message: assistantMessage,
        // relevantSections: relevantSections.map((section) => section.title),
        // confidence,
      }
    } catch (error) {
      console.error('处理消息时出错:', error)
      return {
        message: '抱歉，处理您的消息时出现了错误。请稍后再试。',
        // confidence: 0,
      }
    }
  }

  /**
   * 构建系统提示
   */
  private buildSystemPrompt(relevantSections: string | null): string {
    let prompt = `你是phil的私人助理。请根据以下知识库信息回答问题：

知识库内容：${relevantSections}
    
`
    // relevantSections.forEach((section) => {
    //   prompt += `标题: ${section.title}\n内容: ${section.content}\n\n`
    // })

    prompt += `
回答要求：
1. 基于提供的知识库内容准确回答问题
2. 如果问题超出知识库范围，请明确说明
3. 保持回答简洁明了
4. 使用中文回答
5. 如果相关，可以引用具体的项目或成就
6. 回答的内容 不要有 ### 或者 **
7. 必须分点回答，使用清晰的编号格式，每条要点后必须带换行符

格式要求：
- 使用数字编号：1. 2. 3. 等
- 每条要点后必须换行
- 要点之间要有明显间隔
- 示例格式：
1. 第一点内容
  
2. 第二点内容
  
3. 第三点内容`

    return prompt
  }

  /**
   * 获取对话历史
   */
  getConversationHistory(): ChatMessage[] {
    return [...this.conversationHistory]
  }

  /**
   * 清空对话历史
   */
  clearHistory(): void {
    this.conversationHistory = []
  }

  /**
   * 获取知识库状态
   */
  isKnowledgeBaseReady(): boolean {
    return true // 简化处理，假设知识库总是准备好的
  }
}
