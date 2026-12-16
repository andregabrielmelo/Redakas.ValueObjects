# Changelog

## [2.0.0](https://github.com/andregabrielmelo/Redakas.ValueObjects/compare/v1.0.0...v2.0.0) (2026-12-16)


### ⚠ BREAKING CHANGES

* the EmailAddress constructor and its Value property are gone. Use EmailAddress.Create or EmailAddress.From, and Address. The local part is no longer lower-cased, so a unique index on the address needs a lower-cased or normalized copy; malformed addresses, addresses over 254 characters, and quoted or non-ASCII ones are refused; and the JSON is a string instead of an object with a Value.

### Features

* give EmailAddress a local part and a domain ([f54282f](https://github.com/andregabrielmelo/Redakas.ValueObjects/commit/f54282fb59045bae17bfa6fd96a6b1d15e48d7a6))
