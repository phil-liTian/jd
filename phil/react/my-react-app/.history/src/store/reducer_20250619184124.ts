/*
 * @Author: phil
 * @Date: 2025-06-19 18:38:05
 */
const initState = {
  count: 0,
};

export default function counterReducer(state = initState, action) {
  switch (action.type) {
    case "increment":
      return { count: state.count + 1 };
    case "decrement":
      return { count: state.count - 1 };
    case "incrementByAmount":
      return { count: state.count + action.payload };
    default:
      throw new Error();
  }
}
