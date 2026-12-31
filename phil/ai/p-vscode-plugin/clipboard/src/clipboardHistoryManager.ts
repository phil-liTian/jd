import * as vscode from 'vscode';

interface ClipboardItem {
  content: string;
  timestamp: number;
  id: string;
}

export class ClipboardHistoryManager {
  private history: ClipboardItem[] = [];
  private maxHistorySize: number = 50;
  private storageKey: string = 'clipboardHistory';
  private duplicateHandling: 'ignore' | 'replace' | 'allow' = 'ignore';
  private context: vscode.ExtensionContext;

  constructor(context: vscode.ExtensionContext, maxHistorySize: number = 50) {
    this.context = context;
    this.maxHistorySize = maxHistorySize;
  }

  /**
   * 初始化，从持久化存储加载历史
   */
  public async initialize(saveHistory: boolean = true): Promise<void> {
    if (saveHistory) {
      await this.loadHistory();
    }
  }

  /**
   * 更新配置
   */
  public updateConfig(maxHistorySize: number, duplicateHandling: 'ignore' | 'replace' | 'allow'): void {
    this.maxHistorySize = maxHistorySize;
    this.duplicateHandling = duplicateHandling;
  }

  /**
   * 添加新的剪切板内容
   */
  public async addItem(content: string): Promise<void> {
    if (!content || content.trim() === '') {
      return;
    }

    const trimmedContent = content.trim();

    if (this.duplicateHandling !== 'allow') {
      const existingIndex = this.history.findIndex(item => item.content === trimmedContent);
      if (existingIndex !== -1) {
        if (this.duplicateHandling === 'replace') {
          this.history.splice(existingIndex, 1);
        } else {
          return;
        }
      }
    }

    const newItem: ClipboardItem = {
      content: trimmedContent,
      timestamp: Date.now(),
      id: this.generateId()
    };

    this.history.unshift(newItem);

    this.trimHistory();

    await this.saveHistory();
  }

  /**
   * 获取所有历史项
   */
  public getHistory(): ClipboardItem[] {
    return [...this.history];
  }

  /**
   * 清空历史
   */
  public async clearHistory(): Promise<void> {
    this.history = [];
    await this.saveHistory();
  }

  /**
   * 搜索历史项
   */
  public searchHistory(query: string): ClipboardItem[] {
    if (!query) {
      return this.getHistory();
    }
    const lowerQuery = query.toLowerCase();
    return this.history.filter(item =>
      item.content.toLowerCase().includes(lowerQuery)
    );
  }

  /**
   * 获取指定ID的项目
   */
  public getItem(id: string): ClipboardItem | undefined {
    return this.history.find(item => item.id === id);
  }

  /**
   * 从持久化存储加载历史
   */
  private async loadHistory(): Promise<void> {
    try {
      const stored = this.context.globalState.get<ClipboardItem[]>(this.storageKey);
      if (stored) {
        this.history = stored;
      }
    } catch (error) {
      console.error('Failed to load clipboard history:', error);
    }
  }

  /**
   * 保存历史到持久化存储
   */
  private async saveHistory(): Promise<void> {
    try {
      await this.context.globalState.update(this.storageKey, this.history);
    } catch (error) {
      console.error('Failed to save clipboard history:', error);
    }
  }

  /**
   * 限制历史大小
   */
  private trimHistory(): void {
    if (this.history.length > this.maxHistorySize) {
      this.history = this.history.slice(0, this.maxHistorySize);
    }
  }

  /**
   * 生成唯一ID
   */
  private generateId(): string {
    return `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
  }

  /**
   * 格式化时间戳为可读字符串
   */
  public formatTimestamp(timestamp: number): string {
    const now = Date.now();
    const diff = now - timestamp;

    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);

    if (minutes < 1) {
      return '刚刚';
    } else if (minutes < 60) {
      return `${minutes}分钟前`;
    } else if (hours < 24) {
      return `${hours}小时前`;
    } else if (days < 7) {
      return `${days}天前`;
    } else {
      const date = new Date(timestamp);
      return `${date.getMonth() + 1}/${date.getDate()}`;
    }
  }
}
