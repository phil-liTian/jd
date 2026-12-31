export const formatResonse = (str: any) => {
  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(str),
      },
    ],
  };
};
