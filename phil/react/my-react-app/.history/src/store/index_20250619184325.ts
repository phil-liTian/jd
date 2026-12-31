/*
 * @Author: phil
 * @Date: 2025-06-19 18:35:02
 */
import { createStore } from "redux";
import counterReducer from "./reducer";

const store = createStore({
  reducer: {
    counter: counterReducer,
  },
});

export default store;
