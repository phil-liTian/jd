export const listenMicroAppStateChange = (callback: (data: any) => void) => {
  window.addEventListener("my-micro-app-event", (e: any) => {
    callback(e.detail);
  });
};
