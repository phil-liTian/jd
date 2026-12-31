const url =
  "https://storage.jd.com/taro/aigc-ui/1.0.19/aigcjdfe-autobots-full.umd.js";
const agentId = "16471";
const token = "e15b3fa7735a46b6beea4c99de257059";

function loadScript(url, callback) {
  const script = document.createElement("script");
  script.type = "text/javascript";
  script.src = url;
  script.onload = callback;
  document.head.appendChild(script);
}

function createAIAssistant() {
  const assistant = document.createElement("div");
  const span = document.createElement("span");
  span.textContent = "AI助理";
  assistant.id = "ai-autobots";
  assistant.appendChild(span);
  console.log("assistant", assistant);

  assistant.style.cssText = `
    position: fixed;
    bottom: 20px;
    right: 10px;
    width: 40px;
    height: 100px;
    text-align: center;
    background-color: #007bff;
    color: white;
    padding: 10px;
    border-radius: 20px;
    font-size: 14px;
    z-index: 1000;
    cursor: pointer;
  `;
  document.body.appendChild(assistant);
}

loadScript(url, () => {
  createAIAssistant();

  window["autobots-full"].renderAiChatBubble(
    {
      width: 500,
      height: 700,
      chatInfo: {
        customHost: "https://aigc.jd.com",
        agentId,
        token,
      },
    },
    "ai-autobots"
  );
});
