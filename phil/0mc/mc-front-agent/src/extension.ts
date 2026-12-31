import * as vscode from 'vscode';
import { HelloWorldPanel } from './HelloWorldPanel';

export function activate(context: vscode.ExtensionContext) {
  console.log('JSON Formatter Extension is now active!');

  const disposable = vscode.commands.registerCommand('helloworld.showPanel', () => {
    HelloWorldPanel.createOrShow(context.extensionUri);
  });

  context.subscriptions.push(disposable);
}

export function deactivate() {
  console.log('JSON Formatter Extension is now deactivated');

  if (HelloWorldPanel.currentPanel) {
    HelloWorldPanel.currentPanel.dispose();
  }
}
