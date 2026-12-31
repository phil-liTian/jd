import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import {
  renderWithQiankun,
  qiankunWindow,
} from "vite-plugin-qiankun/dist/helper";
// import "./index.css";
import App from "./App.tsx";

function render(props: any = {}) {
  const { container } = props;
  const root = container ? container.querySelector("#root") : null;
  createRoot(root || document.querySelector("#root")!).render(
    <StrictMode>
      <App />
    </StrictMode>
  );
}

if (!qiankunWindow.__POWERED_BY_QIANKUN__) {
  render();
}

renderWithQiankun({
  mount(props) {
    render(props);
  },
  bootstrap() {
    console.log("bootstrap");
    // render();
  },
  unmount(props: any) {
    console.log("unmount");
    const { container } = props;
    const mountRoot = container?.querySelector("#root");
    // ReactDOM.unmountComponentAtNode(
    //   mountRoot || document.querySelector("#root")
    // );
  },
  update(props: any) {
    console.log("update");
  },
});
