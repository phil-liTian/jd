import { verifyApartmentIdentity as verifyIdentity } from '../../../../extra/apis/officeIdentity'

export function verifyApartmentIdentity () {
  return verifyIdentity().then(data => ({
    authenticated: data.verified,
    relations: data.relations,
  }))
}
