let lastClipboardContent = '';

async function readClipboard() {
  try {
    const text = await navigator.clipboard.readText();
    return text;
  } catch (error) {
    return null;
  }
}

async function monitorClipboard() {
  const currentText = await readClipboard();

  if (currentText && currentText !== lastClipboardContent && currentText.trim() !== '') {
    lastClipboardContent = currentText;

    chrome.runtime.sendMessage({
      type: 'clipboardChange',
      content: currentText,
      timestamp: Date.now()
    });
  }
}

document.addEventListener('copy', () => {
  setTimeout(monitorClipboard, 100);
});

document.addEventListener('cut', () => {
  setTimeout(monitorClipboard, 100);
});

document.addEventListener('paste', () => {
  setTimeout(monitorClipboard, 100);
});

document.addEventListener('keydown', (e) => {
  if ((e.ctrlKey || e.metaKey) && e.key === 'c') {
    setTimeout(monitorClipboard, 100);
  }
});

setInterval(monitorClipboard, 2000);
