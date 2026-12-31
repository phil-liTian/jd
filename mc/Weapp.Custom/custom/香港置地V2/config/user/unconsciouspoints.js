module.exports = [{
  rule: '((/a\\/user\\/\\d*\\/unconsciouspoints$)|(/a\\/user\\/\\d*\\/unconsciouspoints\\?))',
  path: '/unconsciouspoints/index',
  subpackage: 'views/user',
  auth: true,
  isNew: true,
  meta: {
    businessSrc: 5,
    mrk: '',
  },
}]
