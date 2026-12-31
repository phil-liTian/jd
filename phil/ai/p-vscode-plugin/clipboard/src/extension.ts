import * as vscode from 'vscode';
import { ClipboardHistoryManager } from './clipboardHistoryManager';

let clipboardHistory: ClipboardHistoryManager;
let previousClipboardContent: string = '';
let debounceTimer: NodeJS.Timeout | null = null;

export function activate(context: vscode.ExtensionContext) {
  console.log('Clipboard History extension is now active!');

  const config = vscode.workspace.getConfiguration('clipboardHistory');
  const maxHistorySize = config.get<number>('maxHistorySize', 50);
  const saveHistory = config.get<boolean>('saveHistory', true);
  const duplicateHandling = config.get<'ignore' | 'replace' | 'allow'>('duplicateHandling', 'ignore');

  clipboardHistory = new ClipboardHistoryManager(context, maxHistorySize);
  clipboardHistory.updateConfig(maxHistorySize, duplicateHandling);

  clipboardHistory.initialize(saveHistory).then(() => {
    console.log(`Loaded ${clipboardHistory.getHistory().length} clipboard history items`);
  });

  const showHistoryCommand = vscode.commands.registerCommand('clipboardHistory.showHistory', async () => {
    await showClipboardHistory();
  });

  const clearHistoryCommand = vscode.commands.registerCommand('clipboardHistory.clearHistory', async () => {
    await clipboardHistory.clearHistory();
    vscode.window.showInformationMessage('剪切板历史已清空');
  });

  context.subscriptions.push(showHistoryCommand, clearHistoryCommand);

  watchClipboard();

  vscode.workspace.onDidChangeConfiguration((event) => {
    if (event.affectsConfiguration('clipboardHistory')) {
      const newConfig = vscode.workspace.getConfiguration('clipboardHistory');
      const newMaxSize = newConfig.get<number>('maxHistorySize', 50);
      const newDuplicateHandling = newConfig.get<'ignore' | 'replace' | 'allow'>('duplicateHandling', 'ignore');
      clipboardHistory.updateConfig(newMaxSize, newDuplicateHandling);
    }
  });
}

function watchClipboard(): void {
  const checkInterval = 1000;

  setInterval(async () => {
    try {
      const currentContent = await vscode.env.clipboard.readText();

      if (currentContent && currentContent !== previousClipboardContent) {
        previousClipboardContent = currentContent;

        if (debounceTimer) {
          clearTimeout(debounceTimer);
        }

        debounceTimer = setTimeout(async () => {
          await clipboardHistory.addItem(currentContent);
          debounceTimer = null;
        }, 500);
      }
    } catch (error) {
      console.error('Error reading clipboard:', error);
    }
  }, checkInterval);
}

async function showClipboardHistory(): Promise<void> {
  const history = clipboardHistory.getHistory();

  if (history.length === 0) {
    vscode.window.showInformationMessage('剪切板历史为空');
    return;
  }

  const items = history.map(item => {
    const preview = item.content.length > 50
      ? item.content.substring(0, 50) + '...'
      : item.content;

    const timeAgo = clipboardHistory.formatTimestamp(item.timestamp);

    return {
      label: preview,
      detail: `${timeAgo}`,
      description: '',
      item: item
    };
  });

  const selected = await vscode.window.showQuickPick(items, {
    placeHolder: '搜索剪切板历史...',
    matchOnDetail: true,
    matchOnDescription: true,
    canPickMany: false
  });

  if (selected) {
    const editor = vscode.window.activeTextEditor;

    if (editor) {
      await editor.edit(editBuilder => {
        const selection = editor.selection;
        if (!selection.isEmpty) {
          editBuilder.replace(selection, selected.item.content);
        } else {
          editBuilder.insert(selection.active, selected.item.content);
        }
      });
    } else {
      await vscode.env.clipboard.writeText(selected.item.content);
      vscode.window.showInformationMessage('已复制到剪切板');
    }
  }
}

export function deactivate() {
  if (debounceTimer) {
    clearTimeout(debounceTimer);
  }
}
