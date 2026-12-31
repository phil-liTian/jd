/*
 * @Author: phil
 * @Date: 2026-11-09 17:03:58
 */
/**
 * Hello World 示例页面
 *
 * @format
 */

import React from 'react';
import {
  StatusBar,
  StyleSheet,
  Text,
  useColorScheme,
  View,
} from 'react-native';

function App(): React.JSX.Element {
  const isDarkMode = useColorScheme() === 'dark';
  const textColor = isDarkMode ? '#ffffff' : '#111111';
  const subTextColor = isDarkMode ? '#bbbbbb' : '#666666';
  const backgroundColor = isDarkMode ? '#1a1a1a' : '#ffffff';

  return (
    <View style={[styles.container, { backgroundColor }]}>
      <StatusBar
        barStyle={isDarkMode ? 'light-content' : 'dark-content'}
      />
      <View style={styles.content}>
        <Text style={[styles.title, { color: textColor }]}>
          Hello, World1!
        </Text>
        <Text style={[styles.subtitle, { color: subTextColor }]}>
          我的第一个 React Native 应用
        </Text>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
  },
  content: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
  },
  title: {
    fontSize: 28,
    fontWeight: 'bold',
  },
  subtitle: {
    fontSize: 16,
    marginTop: 8,
  },
});

export default App;
