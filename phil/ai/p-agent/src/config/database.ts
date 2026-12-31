/*
 * @Author: phil
 * @Date: 2026-01-09 19:42:46
 */
import mysql from 'mysql2/promise'
import dotenv from 'dotenv'

dotenv.config()

// 检查必要的环境变量
const requiredEnvVars = [
  'DB_HOST',
  'DB_PORT',
  'DB_USER',
  'DB_PASSWORD',
  'DB_NAME'
]

const missingVars = requiredEnvVars.filter(varName => !process.env[varName])
if (missingVars.length > 0) {
  throw new Error(`缺少必要的环境变量: ${missingVars.join(', ')}`)
}

// 数据库配置
export const dbConfig = {
  host: process.env.DB_HOST! || '47.97.58.228',
  port: parseInt(process.env.DB_PORT!, 10),
  user: process.env.DB_USER!,
  password: process.env.DB_PASSWORD!,
  database: process.env.DB_NAME!,
  waitForConnections: true,
  connectionLimit: 10,
  queueLimit: 0,
  charset: 'utf8mb4'
}
// 创建连接池
export const pool = mysql.createPool(dbConfig)

// 测试数据库连接
export const testConnection = async (): Promise<boolean> => {
  try {
    const connection = await pool.getConnection()
    console.log('数据库连接成功')
    connection.release()
    return true
  } catch (error) {
    console.error('数据库连接失败:', error)
    return false
  }
}

// 执行查询的通用函数
export const query = async (sql: string, params?: any[]): Promise<any> => {
  try {
    const [rows] = await pool.execute(sql, params)
    return rows
  } catch (error) {
    console.error('数据库查询错误:', error)
    throw error
  }
}

export default pool