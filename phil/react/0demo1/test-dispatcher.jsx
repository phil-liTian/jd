import React, { useState, useEffect } from 'react';

function TestDispatcher() {
  const [count, setCount] = useState(0);
  
  useEffect(() => {
    console.log('=== Testing Dispatcher ===');
    console.log('NODE_ENV:', import.meta.env.MODE);
    console.log('PROD:', import.meta.env.PROD);
    console.log('DEV:', import.meta.env.DEV);
  }, []);

  return (
    <div>
      <h2>测试 Dispatcher</h2>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>增加</button>
    </div>
  );
}

export default TestDispatcher;