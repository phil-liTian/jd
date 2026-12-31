const MAX_ITEMS = 100;

chrome.runtime.onInstalled.addListener(() => {
  console.log('Clipboard History extension installed');
});

chrome.commands.onCommand.addListener((command) => {
  if (command === 'paste-clipboard-item') {
    chrome.action.openPopup();
  }
});

chrome.runtime.onMessage.addListener((message, sender, sendResponse) => {
  if (message.type === 'clipboardChange') {
    handleClipboardChange(message.content, message.timestamp);
  }
});

async function handleClipboardChange(content, timestamp) {
  const history = await getStorage('clipboardHistory') || [];

  const existingItem = history.find(item => item.content === content);
  if (existingItem) {
    existingItem.timestamp = timestamp || Date.now();
    history.sort((a, b) => b.timestamp - a.timestamp);
  } else {
    history.unshift({
      content,
      timestamp: timestamp || Date.now()
    });
  }

  if (history.length > MAX_ITEMS) {
    history.length = MAX_ITEMS;
  }

  await saveToStorage('clipboardHistory', history);
}

function getStorage(key) {
  return new Promise((resolve) => {
    chrome.storage.local.get([key], (result) => {
      resolve(result[key]);
    });
  });
}

function saveToStorage(key, value) {
  return new Promise((resolve) => {
    chrome.storage.local.set({ [key]: value }, () => {
      resolve();
    });
  });
}
