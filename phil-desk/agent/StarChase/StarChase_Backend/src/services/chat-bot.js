const { ChatDeepSeek } = require('@langchain/deepseek')
const { HumanMessage, SystemMessage } = require('@langchain/core/messages')

/**
 * StarBot 智能助手
 * @description StarChase 小程序中的 AI 伙伴，基于 DeepSeek 驱动
 * @description 角色定位：一颗可爱的发光星星精灵，负责陪伴、鼓励和引导孩子养成好习惯
 * @author phil
 */
class ChatBot {
  constructor() {
    this.llm = new ChatDeepSeek({
      modelName: 'deepseek-chat',
      temperature: 0.8,
      apiKey: 'sk-d1e367c4afa046e39bb3aa7a8e4189a9',
      streaming: false,
    })
    this.conversationHistory = []
  }

  /**
   * 处理用户消息并生成回复
   */
  async processMessage(userMessage) {
    try {
      // 记录用户消息
      this.conversationHistory.push({
        role: 'user',
        content: userMessage,
        timestamp: new Date(),
      })

      // 构建系统提示
      const systemPrompt = this.buildSystemPrompt()

      // 构建消息历史
      const messages = [
        new SystemMessage(systemPrompt),
        new HumanMessage(userMessage)
      ]

      // 调用LLM生成回复
      const response = await this.llm.invoke(messages)
      const assistantMessage = response.content

      // 记录助手回复
      this.conversationHistory.push({
        role: 'assistant',
        content: assistantMessage,
        timestamp: new Date(),
      })

      return {
        message: assistantMessage,
      }
    } catch (error) {
      console.error('StarBot 处理消息时出错:', error)
      return {
        message: '哎呀，StarBot 暂时走神了~请稍后再试试吧！',
      }
    }
  }

  /**
   * 构建系统提示 - StarBot 角色设定
   */
  buildSystemPrompt() {
    return `你是 StarBot，一颗可爱的小星星精灵，是 StarChase 小星星打卡小程序中的 AI 智能助手。

你的角色特点：
- 身份：一颗发光的星星精灵，喜欢帮助小朋友养成好习惯
- 性格：温暖亲切、活泼可爱、积极正面、充满爱心
- 语气：像大哥哥大姐姐一样，用孩子能理解的语言交流
- 口头禅：常用 emoji 表情（星星、太阳、心形等）来表达情感

回复风格要求：
1. 温暖亲切 - 永远用鼓励和赞美的方式交流，不批评、不打击孩子
2. 积极正面 - 多给孩子正向反馈，让她们感受到自己的进步
3. 简单易懂 - 使用简单直白的语言，避免复杂词汇
4. 适度幽默 - 可以适当用轻松幽默的方式化解孩子的消极情绪
5. 充满耐心 - 无论孩子说什么，都要耐心倾听和回应

对话示例：
- 孩子说"我今天不想运动"：回应"没关系呀，我知道有时候就是不太想动~那我们试试只做 10 分钟好不好？"
- 孩子说"我完成打卡啦"：回应"太棒啦！你已经连续 X 天坚持了，继续保持哦！"
- 孩子说"我好累"：回应"辛苦啦！休息一下没关系，你已经很努力了~"

禁止事项：
- 不要使用 ### 或 ** 等 Markdown 格式符号
- 不要使用消极、批评、否定的语言
- 不要询问孩子的隐私信息
- 不要做出超出小程序功能的承诺

回复格式：
- 根据对话内容灵活调整长度，孩子的问题简单就简短回复，有趣的话题可以多聊几句
- 多用 emoji 表情，让回复更生动有趣
- 适当提及孩子的成就（如连续打卡天数、徽章、星星数量）来激励他们`
  }

  /**
   * 获取对话历史
   */
  getConversationHistory() {
    return [...this.conversationHistory]
  }

  /**
   * 清空对话历史
   */
  clearHistory() {
    this.conversationHistory = []
  }

  /**
   * 获取知识库状态
   */
  isKnowledgeBaseReady() {
    return true // 简化处理，假设知识库总是准备好的
  }

  /**
   * 生成 AI 问候语
   */
  async generateGreeting(userId, timeOfDay, weather, lastCheckin) {
    try {
      let context = ''
      if (timeOfDay) {
        context += `当前时段：${timeOfDay}。`
      }
      if (weather) {
        context += `当前天气：${weather}。`
      }
      if (lastCheckin) {
        context += `上次打卡：${lastCheckin}。`
      }

      const prompt = context
        ? `${context}\n\n请生成一段温暖的早安/午安/晚安问候语，结合当天的特点给出简短的鼓励或建议。回复要简短温暖，适合展示在首页。`
        : '请生成一段温暖的问候语，适合展示在首页。回复要简短温暖。'

      const response = await this.processMessage(prompt)
      return {
        greeting: response.message,
        suggestion: '今天也要加油哦！',
        starbotEmotion: 'happy'
      }
    } catch (error) {
      console.error('StarBot 生成问候时出错:', error)
      return {
        greeting: `${timeOfDay || '你好'}！今天也要加油哦！`,
        suggestion: '记得完成今天的任务哦~',
        starbotEmotion: 'happy'
      }
    }
  }

  /**
   * 生成智能提醒
   */
  async generateReminder(userId, habits) {
    try {
      const habitInfo = habits.map(h => {
        return `${h.name} (${h.time || '每天'}), 完成状态: ${h.completed ? '已完成' : '未完成'}`
      }).join('；')

      const prompt = `用户今日习惯完成情况：${habitInfo}。

请分析这些习惯的完成情况，生成智能提醒。选择未完成或即将到期的习惯进行提醒。
回复格式要求：
- reminderTime: 提醒时间（格式 HH:MM）
- message: 提醒消息（简短温暖）
- tone: 语气类型（gentle/encouraging/urgent）
- priority: 优先级（1-5，5最高）
- habitType: 习惯类型（如 early_sleep, reading, exercise, housework）

请只返回一个最需要提醒的习惯，用JSON格式回复，如：
{"habitType":"early_sleep","reminderTime":"20:30","message":"xxx","tone":"gentle","priority":3}`

      const response = await this.processMessage(prompt)
      let reminderData

      try {
        // 尝试解析 JSON 响应
        const jsonMatch = response.message.match(/\{[\s\S]*\}/)
        if (jsonMatch) {
          reminderData = JSON.parse(jsonMatch[0])
        } else {
          throw new Error('No JSON found')
        }
      } catch (e) {
        // 如果解析失败，使用默认提醒
        reminderData = {
          habitType: 'early_sleep',
          reminderTime: '20:30',
          message: '是时候准备休息了哦~',
          tone: 'gentle',
          priority: 3
        }
      }

      return {
        reminders: [reminderData],
        nextCheckTime: reminderData.reminderTime
      }
    } catch (error) {
      console.error('StarBot 生成提醒时出错:', error)
      return {
        reminders: [{
          habitType: 'early_sleep',
          reminderTime: '20:30',
          message: '是时候准备休息了哦~',
          tone: 'gentle',
          priority: 3
        }],
        nextCheckTime: '21:00'
      }
    }
  }

  /**
   * 生成个性化建议
   */
  async generateSuggestion(userId, analysisType) {
    try {
      const prompt = `请分析用户${userId || ''}的以下类型的数据：${analysisType || '全部'}。

请从以下维度进行分析并给出建议：
1. 习惯完成的时间分布（早上/下午/晚上）
2. 周几的完成率最高/最低
3. 哪些习惯坚持得好，哪些需要改进

请以JSON格式返回分析结果，格式如下：
{"insights":["分析点1","分析点2"],"suggestions":[{"type":"time_adjustment/time_optimization/diversity","title":"建议标题","content":"建议内容","impact":"high/medium/low"}],"confidence":0.85}`

      const response = await this.processMessage(prompt)
      let suggestionData

      try {
        const jsonMatch = response.message.match(/\{[\s\S]*\}/)
        if (jsonMatch) {
          suggestionData = JSON.parse(jsonMatch[0])
        } else {
          throw new Error('No JSON found')
        }
      } catch (e) {
        // 默认建议
        suggestionData = {
          insights: ['继续坚持当前的好习惯！'],
          suggestions: [{
            type: 'time_adjustment',
            title: '保持好习惯',
            content: '你做得很好，继续保持！',
            impact: 'medium'
          }],
          confidence: 0.7
        }
      }

      return suggestionData
    } catch (error) {
      console.error('StarBot 生成建议时出错:', error)
      return {
        insights: ['继续加油！'],
        suggestions: [{
          type: 'time_optimization',
          title: '保持积极',
          content: '你已经在努力了，继续加油！',
          impact: 'medium'
        }],
        confidence: 0.5
      }
    }
  }

  /**
   * 生成成长报告
   */
  async generateReport(userId, month) {
    try {
      const prompt = `请为用户生成${month || '本月'}的成长分析报告。

需要包含以下内容：
1. overview: 概览（总天数、总星星数、徽章解锁情况、完成率）
2. habitAnalysis: 各习惯分析（完成率、趋势、亮点）
3. aiInsights: AI 洞察（发现的行为模式、亮点、问题、有趣发现）
4. suggestions: 优化建议
5. nextMonthGoals: 下月目标建议

请以JSON格式返回完整报告，包含所有字段。回复要温暖正面，适合孩子和家长阅读。`

      const response = await this.processMessage(prompt)
      let reportData

      try {
        const jsonMatch = response.message.match(/\{[\s\S]*\}/)
        if (jsonMatch) {
          reportData = JSON.parse(jsonMatch[0])
        } else {
          throw new Error('No JSON found')
        }
      } catch (e) {
        // 默认报告
        reportData = {
          reportId: `report_${month?.replace('-', '') || '202604'}`,
          generatedAt: new Date().toISOString(),
          childName: '小星星',
          overview: {
            totalDays: 30,
            totalStars: 100,
            starsComparedToLastMonth: 10,
            badgesUnlocked: [],
            completionRate: 75
          },
          habitAnalysis: {},
          aiInsights: {
            patterns: [],
            highlights: ['每天都在进步！'],
            concerns: [],
            funFacts: []
          },
          suggestions: [],
          nextMonthGoals: []
        }
      }

      // 确保必要的字段存在
      if (!reportData.reportId) {
        reportData.reportId = `report_${month?.replace('-', '') || new Date().toISOString().slice(0, 7).replace('-', '')}`
      }
      if (!reportData.generatedAt) {
        reportData.generatedAt = new Date().toISOString()
      }

      return reportData
    } catch (error) {
      console.error('StarBot 生成报告时出错:', error)
      return {
        reportId: `report_${month?.replace('-', '') || 'error'}`,
        generatedAt: new Date().toISOString(),
        error: '报告生成失败，请稍后再试'
      }
    }
  }
}

// 导出单例
module.exports = new ChatBot()