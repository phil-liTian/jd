/*
 * @Author: phil
 * @Date: 2026-02-03 11:41:14
 */
import { Router, Request, Response, NextFunction } from 'express'
import axios from 'axios'

const router: Router = Router()

/**
 * POST /translate
 * 中转有道翻译接口
 */
router.post(
  '/translate',
  async (req: Request, res: Response, _next: NextFunction) => {
    try {
      const { text, from = 'AUTO', to = 'AUTO' } = req.body

      if (!text || typeof text !== 'string') {
        return res.status(400).json({
          success: false,
          code: 'INVALID_TEXT',
          message: '翻译文本不能为空',
          data: null,
          timestamp: new Date().toISOString(),
        })
      }

      const response = await axios.post(
        'https://fanyi.youdao.com/translate',
        {
          i: text,
          from: from,
          to: to,
          doctype: 'json',
        },
        {
          headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
          },
          transformRequest: [
            (data) => {
              return Object.keys(data)
                .map((key) => `${key}=${encodeURIComponent(data[key])}`)
                .join('&')
            },
          ],
        }
      )
      console.log('response', response.data);
      
      return res.json({
        success: true,
        code: 'SUCCESS',
        message: '翻译成功',
        data: response.data,
        timestamp: new Date().toISOString(),
      })
    } catch (error) {
      console.error('Error translating text:', error)

      if (error instanceof Error) {
        return res.status(500).json({
          success: false,
          code: 'INTERNAL_ERROR',
          message: '翻译时出现错误',
          data: null,
          timestamp: new Date().toISOString(),
        })
      }

      return res.status(500).json({
        success: false,
        code: 'UNKNOWN_ERROR',
        message: '未知错误',
        data: null,
        timestamp: new Date().toISOString(),
      })
    }
  }
)

export default router
