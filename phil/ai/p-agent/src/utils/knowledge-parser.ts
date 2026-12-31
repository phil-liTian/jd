/*
 * @Author: phil
 * @Date: 2026-01-08 20:28:55
 */
import marked from "marked";
import { readFileSync } from "fs"; // Node.js 环境；前端用 FileReader
import { join } from "path";

// 读取 MD 文件（Node.js 版）
const loadMDContent = (filePath: string): string => {
  try {
    return readFileSync(filePath, "utf-8"); // 直接读取文本内容
  } catch (err) {
    console.error("读取 MD 文件失败：", err);
    return "";
  }
};

// 调用：替换为你的 MD 文件路径
export const rawMDContent = loadMDContent(join(process.cwd(), 'src', 'utils', 'me.md'));

// 数智用户业务部
export const rawMCMDContent = loadMDContent(join(process.cwd(), 'src', 'utils', 'mc.md'));

// 解析 MD 结构化内容
const parseMDStructure = (mdContent: string) => {
  const tokens = marked.lexer(mdContent); // 生成 MD 语法树
  const parsedResult = {
    plainText: marked.parse(mdContent), // 纯文本（去除 MD 标记）
    headings: [] as { level: number; text: string }[], // 所有标题
    lists: [] as string[], // 所有列表项
    codeBlocks: [] as { lang: string | undefined; content: string }[], // 所有代码块
  };

  // 遍历语法树，提取指定内容
  tokens.forEach((token) => {
    // 提取标题（1-6级）
    if (token.type === "heading") {
      parsedResult.headings.push({ level: token.depth, text: token.text });
    }
    // 提取列表项
    if (token.type === "list_item") {
      parsedResult.lists.push(token.text);
    }
    // 提取代码块
    if (token.type === "code") {
      parsedResult.codeBlocks.push({ lang: token.lang, content: token.text });
    }
  });
  return parsedResult;
};


// 调用：解析已读取的 MD 内容
export const parsedMD = parseMDStructure(rawMDContent);
console.log("提取的二级标题：", parsedMD.headings.filter(h => h.level === 2));

// 示例：仅保留 MD 中「核心功能」章节的内容
const filterMDContent = (mdContent: string, targetChapter: string) => {
  const chapterRegex = new RegExp(`## ${targetChapter}[\\s\\S]*?(?=## |$)`, "g");
  const matched = mdContent.match(chapterRegex);
  return matched ? matched[0] : "未找到指定章节";
};

// 调用：提取「核心功能」章节
export const coreFuncContent = filterMDContent(rawMDContent, "核心功能");