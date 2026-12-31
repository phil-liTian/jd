/*
 * @Author: phil
 * @Date: 2025-06-17 09:58:33
 */
import { useLocation } from "react-router";
export function About() {
  const location = useLocation();
  console.log("location", location);
  return <div>about</div>;
}
