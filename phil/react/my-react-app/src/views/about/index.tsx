/*
 * @Author: phil
 * @Date: 2025-06-17 09:58:33
 */
import { useLocation } from "react-router";
import { version } from "antd";
import { useSelector } from "react-redux";
export function About() {
  const location = useLocation();
  const { count } = location.state;
  const { count: shareCount } = useSelector((state: any) => state.counter);
  return (
    <div>
      about: {count} {shareCount}
      <div>antd: {version}</div>
    </div>
  );
}
