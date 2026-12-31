/*
 * @Author: phil
 * @Date: 2025-06-17 09:58:33
 */
import { useLocation } from "react-router";
export function About() {
  const location = useLocation();
  console.log("location", location);
  const { count } = location.state;
  console.log("count", count);
  return <div>about: {count}</div>;
}
