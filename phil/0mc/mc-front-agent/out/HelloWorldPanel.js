"use strict";
var __createBinding = (this && this.__createBinding) || (Object.create ? (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    var desc = Object.getOwnPropertyDescriptor(m, k);
    if (!desc || ("get" in desc ? !m.__esModule : desc.writable || desc.configurable)) {
      desc = { enumerable: true, get: function() { return m[k]; } };
    }
    Object.defineProperty(o, k2, desc);
}) : (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    o[k2] = m[k];
}));
var __setModuleDefault = (this && this.__setModuleDefault) || (Object.create ? (function(o, v) {
    Object.defineProperty(o, "default", { enumerable: true, value: v });
}) : function(o, v) {
    o["default"] = v;
});
var __importStar = (this && this.__importStar) || (function () {
    var ownKeys = function(o) {
        ownKeys = Object.getOwnPropertyNames || function (o) {
            var ar = [];
            for (var k in o) if (Object.prototype.hasOwnProperty.call(o, k)) ar[ar.length] = k;
            return ar;
        };
        return ownKeys(o);
    };
    return function (mod) {
        if (mod && mod.__esModule) return mod;
        var result = {};
        if (mod != null) for (var k = ownKeys(mod), i = 0; i < k.length; i++) if (k[i] !== "default") __createBinding(result, mod, k[i]);
        __setModuleDefault(result, mod);
        return result;
    };
})();
Object.defineProperty(exports, "__esModule", { value: true });
exports.HelloWorldPanel = void 0;
const vscode = __importStar(require("vscode"));
class HelloWorldPanel {
    static createOrShow(extensionUri) {
        const column = vscode.window.activeTextEditor
            ? vscode.window.activeTextEditor.viewColumn
            : undefined;
        if (HelloWorldPanel.currentPanel) {
            HelloWorldPanel.currentPanel._panel.reveal(column);
            return;
        }
        const panel = vscode.window.createWebviewPanel('helloworld', 'JSON Formatter', column || vscode.ViewColumn.One, {
            enableScripts: true,
            localResourceRoots: [
                vscode.Uri.joinPath(extensionUri, 'media'),
                vscode.Uri.joinPath(extensionUri, 'node_modules')
            ]
        });
        HelloWorldPanel.currentPanel = new HelloWorldPanel(panel, extensionUri);
    }
    constructor(panel, extensionUri) {
        this._disposables = [];
        this._panel = panel;
        this._panel.webview.html = this._getHtmlForWebview(this._panel.webview, extensionUri);
        this._panel.onDidDispose(() => this.dispose(), null, this._disposables);
    }
    dispose() {
        HelloWorldPanel.currentPanel = undefined;
        this._panel.dispose();
        while (this._disposables.length) {
            const disposable = this._disposables.pop();
            if (disposable) {
                disposable.dispose();
            }
        }
    }
    _getHtmlForWebview(webview, extensionUri) {
        const nonce = getNonce();
        return `<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src ${webview.cspSource} 'unsafe-inline'; script-src 'nonce-${nonce}';">
  <title>JSON Formatter</title>
  <style>
    * {
      box-sizing: border-box;
    }

    body {
      padding: 20px;
      font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, sans-serif;
      margin: 0;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
      min-height: 100vh;
    }

    .container {
      max-width: 1400px;
      margin: 0 auto;
    }

    h1 {
      font-size: 36px;
      margin: 0 0 10px 0;
      text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.2);
      text-align: center;
    }

    .subtitle {
      text-align: center;
      font-size: 16px;
      opacity: 0.9;
      margin-bottom: 30px;
    }

    .formatter-container {
      display: grid;
      grid-template-columns: 1fr auto 1fr;
      gap: 20px;
      height: calc(100vh - 160px);
      min-height: 400px;
    }

    .panel {
      background: rgba(255, 255, 255, 0.95);
      backdrop-filter: blur(10px);
      border-radius: 12px;
      padding: 20px;
      box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
      display: flex;
      flex-direction: column;
    }

    .panel-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 15px;
      color: #333;
    }

    .panel-title {
      font-size: 18px;
      font-weight: 600;
      margin: 0;
    }

    textarea {
      flex: 1;
      width: 100%;
      padding: 15px;
      border: 2px solid #e0e0e0;
      border-radius: 8px;
      font-family: 'Courier New', Monaco, monospace;
      font-size: 13px;
      resize: none;
      outline: none;
      transition: border-color 0.3s;
      background: #f8f9fa;
      color: #333;
    }

    textarea:focus {
      border-color: #667eea;
    }

    textarea::placeholder {
      color: #999;
    }

    .button-container {
      display: flex;
      flex-direction: column;
      gap: 15px;
      justify-content: center;
    }

    button {
      padding: 15px 30px;
      font-size: 16px;
      font-weight: 600;
      border: none;
      border-radius: 8px;
      cursor: pointer;
      transition: all 0.3s;
      background: white;
      color: #667eea;
      box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
    }

    button:hover {
      transform: translateY(-2px);
      box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
    }

    button:active {
      transform: translateY(0);
    }

    button.primary {
      background: #667eea;
      color: white;
    }

    button.primary:hover {
      background: #5568d3;
    }

    button.secondary {
      background: #764ba2;
      color: white;
    }

    button.secondary:hover {
      background: #653d91;
    }

    .error-message {
      background: #fee;
      color: #c33;
      padding: 12px;
      border-radius: 6px;
      margin-top: 10px;
      font-size: 14px;
      border-left: 4px solid #c33;
      display: none;
    }

    .success-message {
      background: #efe;
      color: #3c3;
      padding: 12px;
      border-radius: 6px;
      margin-top: 10px;
      font-size: 14px;
      border-left: 4px solid #3c3;
      display: none;
    }

    .actions {
      display: flex;
      gap: 10px;
    }

    .action-btn {
      padding: 8px 15px;
      font-size: 13px;
      background: #667eea;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
      transition: background 0.3s;
    }

    .action-btn:hover {
      background: #5568d3;
    }

    .clear-btn {
      background: #e74c3c;
    }

    .clear-btn:hover {
      background: #c0392b;
    }

    @media (max-width: 1024px) {
      .formatter-container {
        grid-template-columns: 1fr;
        grid-template-rows: auto auto auto;
        height: auto;
      }

      .button-container {
        flex-direction: row;
      }
    }
  </style>
</head>
<body>
  <div class="container">
    <h1>📝 JSON Formatter</h1>
    <p class="subtitle">Format and beautify your JSON data</p>
    
    <div class="formatter-container">
      <div class="panel">
        <div class="panel-header">
          <h2 class="panel-title">Input JSON</h2>
          <div class="actions">
            <button class="action-btn clear-btn" onclick="clearInput()">Clear</button>
            <button class="action-btn" onclick="pasteFromClipboard()">Paste</button>
          </div>
        </div>
        <textarea id="input" placeholder="Paste your JSON here..."></textarea>
        <div id="error" class="error-message"></div>
      </div>
      
      <div class="button-container">
        <button class="primary" onclick="formatJson()">Format ➜</button>
        <button class="secondary" onclick="minifyJson()">Minify ➜</button>
      </div>
      
      <div class="panel">
        <div class="panel-header">
          <h2 class="panel-title">Formatted Output</h2>
          <div class="actions">
            <button class="action-btn" onclick="copyOutput()">Copy</button>
          </div>
        </div>
        <textarea id="output" readonly placeholder="Formatted JSON will appear here..."></textarea>
        <div id="success" class="success-message"></div>
      </div>
    </div>
  </div>
  
  <script nonce="${nonce}">
    function formatJson() {
      const input = document.getElementById('input').value;
      const output = document.getElementById('output');
      const error = document.getElementById('error');
      const success = document.getElementById('success');
      
      error.style.display = 'none';
      success.style.display = 'none';
      
      if (!input.trim()) {
        error.textContent = 'Please enter some JSON to format.';
        error.style.display = 'block';
        return;
      }
      
      try {
        const parsed = JSON.parse(input);
        output.value = JSON.stringify(parsed, null, 2);
        success.textContent = 'JSON formatted successfully!';
        success.style.display = 'block';
      } catch (e) {
        error.textContent = 'Invalid JSON: ' + e.message;
        error.style.display = 'block';
      }
    }
    
    function minifyJson() {
      const input = document.getElementById('input').value;
      const output = document.getElementById('output');
      const error = document.getElementById('error');
      const success = document.getElementById('success');
      
      error.style.display = 'none';
      success.style.display = 'none';
      
      if (!input.trim()) {
        error.textContent = 'Please enter some JSON to minify.';
        error.style.display = 'block';
        return;
      }
      
      try {
        const parsed = JSON.parse(input);
        output.value = JSON.stringify(parsed);
        success.textContent = 'JSON minified successfully!';
        success.style.display = 'block';
      } catch (e) {
        error.textContent = 'Invalid JSON: ' + e.message;
        error.style.display = 'block';
      }
    }
    
    function clearInput() {
      document.getElementById('input').value = '';
      document.getElementById('output').value = '';
      document.getElementById('error').style.display = 'none';
      document.getElementById('success').style.display = 'none';
    }
    
    async function pasteFromClipboard() {
      try {
        const text = await navigator.clipboard.readText();
        document.getElementById('input').value = text;
      } catch (e) {
        alert('Unable to read from clipboard. Please paste manually.');
      }
    }
    
    async function copyOutput() {
      const output = document.getElementById('output').value;
      if (!output) {
        alert('No formatted JSON to copy.');
        return;
      }
      try {
        await navigator.clipboard.writeText(output);
        const success = document.getElementById('success');
        success.textContent = 'Copied to clipboard!';
        success.style.display = 'block';
        setTimeout(() => {
          success.style.display = 'none';
        }, 2000);
      } catch (e) {
        alert('Unable to copy to clipboard.');
      }
    }
  </script>
</body>
</html>`;
    }
}
exports.HelloWorldPanel = HelloWorldPanel;
function getNonce() {
    let text = '';
    const possible = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
    for (let i = 0; i < 32; i++) {
        text += possible.charAt(Math.floor(Math.random() * possible.length));
    }
    return text;
}
//# sourceMappingURL=HelloWorldPanel.js.map