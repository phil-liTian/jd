export default function convertHtmlEntities (str) {
  const htmlEntities = {
    '&lt;': '<',
    '&gt;': '>',
    '&nbsp;': '\u00A0',
    '&amp;': '&',
  }

  return str.replace(/&[a-zA-Z]+;/g, (entity) => {
    return htmlEntities[entity] || entity
  }).replace(/↵/g, '')
}
