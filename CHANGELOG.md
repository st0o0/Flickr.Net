# Changelog

## [0.5.1](https://github.com/st0o0/Flickr.Net/compare/v0.5.0...v0.5.1) (2026-12-25)


### Features

* add slopwatch claude code hook for real-time analysis ([262995f](https://github.com/st0o0/Flickr.Net/commit/262995f7e184d59aa0541904faf67c7cc106dd5d))
* integrate slopwatch analysis with proper error handling ([3f72890](https://github.com/st0o0/Flickr.Net/commit/3f7289007a13236160e5596f99052147e55cdc1b))
* **security:** add push trigger for source scan on main ([c1d280a](https://github.com/st0o0/Flickr.Net/commit/c1d280a419c2856247592ba34f468a77d5871b00))


### Bug Fixes

* **deps:** enable central transitive pinning and pin Microsoft.Bcl.Cryptography to 10.0.16 ([c229b96](https://github.com/st0o0/Flickr.Net/commit/c229b960256e1acdcfd3ae0c88d634151f7c37f2))
* grant pull-requests/issues write permission to labeler and label-sync callers ([63aa4d2](https://github.com/st0o0/Flickr.Net/commit/63aa4d27a3a2614369b6e02fc6da1f4d4635882c))
* resolve analyzer errors without breaking namespace changes ([7e9dfbc](https://github.com/st0o0/Flickr.Net/commit/7e9dfbcbb64ea5cb10cfd463de60141d72f26da7))
* **security:** add packages:read permission for reusable workflow compatibility ([5752e74](https://github.com/st0o0/Flickr.Net/commit/5752e7437e71fd3afcfb2fb62b283fc3f5107418))
* **security:** wire trivy-config in security workflow ([2375b65](https://github.com/st0o0/Flickr.Net/commit/2375b657f6cc50d19d90321036d0afddeb9edc76))
* use CLAUDE_PROJECT_DIR in slopwatch hook for correct working directory ([8474f39](https://github.com/st0o0/Flickr.Net/commit/8474f39886b106df92d945ee69685a5b6f8049f7))


### Documentation

* correct the integration test description in CLAUDE.md ([bd5616d](https://github.com/st0o0/Flickr.Net/commit/bd5616d3620502600165c29f7b78aa7d8d283cb7))
* remove em dashes and simplify wording ([1ea96d0](https://github.com/st0o0/Flickr.Net/commit/1ea96d03e4dc98824edb5049cef47c5f5f94897c))


### Refactoring

* **security:** remove unused trivy.yaml placeholder ([2945d2b](https://github.com/st0o0/Flickr.Net/commit/2945d2b39661427c2c4ef5e05bfce171fa6513e3))
* **security:** simplify permissions, add push trigger ([816da53](https://github.com/st0o0/Flickr.Net/commit/816da53e6417008dd65897e91bffc2513df9ebe5))

## [0.5.0](https://github.com/st0o0/Flickr.Net/compare/v0.4.0...v0.5.0) (2026-09-24)


### ⚠ BREAKING CHANGES

* nullable annotations, XML docs, and init properties across service layer
* seal converters/exceptions, fix JsonException types, modernize SafeNativeMethods removal
* use init-only properties, XML docs, nullable annotations, and sealed types on entities
* replace Newtonsoft.Json with native System.Text.Json XML-to-JSON conversion

### Features

* add missing API methods (getListUserRaw, getAvailable, getPublicPhotos, getLicenseHistory, getMostPopularPhotoDateRange) ([e220fd3](https://github.com/st0o0/Flickr.Net/commit/e220fd37821ff98656bf4e200ea572f29f6665f0))
* implement flickr.places namespace with 15 API methods ([9196469](https://github.com/st0o0/Flickr.Net/commit/91964694bb934c42c2fe4c4889155b2e3f80c997))
* implement flickr.testimonials namespace with 13 API methods ([62a4574](https://github.com/st0o0/Flickr.Net/commit/62a4574192c022257d0a2861480783a9a1036725))
* implement IAsyncDisposable on FlickrClient ([38d442e](https://github.com/st0o0/Flickr.Net/commit/38d442e129895ec9d398db5b9a34f70118690ba7))


### Bug Fixes

* resolve integration test warnings (xUnit1051, xUnit2013, CS8602) ([1c3436d](https://github.com/st0o0/Flickr.Net/commit/1c3436dc6a4e3b20b4c4ed0697a8b09922fa089a))
* resolve nullability warnings in async API methods (CS8620, CS8629, CS8603, CS8604, CS8625, CS8602) ([964dc8b](https://github.com/st0o0/Flickr.Net/commit/964dc8b205801336c5681c3c7516334775d21323))
* resolve nullability warnings in async API methods (CS8769, CS8625, CS8629) ([8ec2a36](https://github.com/st0o0/Flickr.Net/commit/8ec2a36b5456ae69a150ee13fc4e01137d1e6249))
* resolve nullability warnings in entities, extensions and internals (CS8603, CS8604, CS8618) ([c94b669](https://github.com/st0o0/Flickr.Net/commit/c94b669bc2be8a706461bbc4edae141a743184aa))
* resolve nullability warnings in unit tests (CS8602, CS8604) ([9e887e2](https://github.com/st0o0/Flickr.Net/commit/9e887e2e2bae80b817769ceb6c10ac6a38b15791))
* use correct JSON property name _content in ReplacePictureAsync ([71c3c77](https://github.com/st0o0/Flickr.Net/commit/71c3c77b33ee10ef60c5cc6208c15211c4fca66e))
* use softprops/action-gh-release for nupkg upload ([f6ca677](https://github.com/st0o0/Flickr.Net/commit/f6ca6776f5e9a3c3dc1e14da3fc7a7012df4e898))


### Documentation

* add IAsyncDisposable to migration guide ([0de5222](https://github.com/st0o0/Flickr.Net/commit/0de522283ee2900ece01c7d044e8f4b7ca19748d))
* add v0.5.0 migration guide for breaking changes ([cac862a](https://github.com/st0o0/Flickr.Net/commit/cac862ae5f2b87a06b053e442f6e24d6f2dc85b5))
* revamp README with structured sections and more examples ([80a9168](https://github.com/st0o0/Flickr.Net/commit/80a91688149d2c9bf3996cc4f642e4f9ad7efce3))


### Refactoring

* improve internals (stream deserialization, StreamedContent, ConfigureAwait) ([de0e797](https://github.com/st0o0/Flickr.Net/commit/de0e797ddd38e8044f9be5b9a1d2eabf759f242b))
* make FlickrClient URL properties internal for testability ([23d7bab](https://github.com/st0o0/Flickr.Net/commit/23d7babf1f0b7ade8354146647390e91671588c4))
* nullable annotations, XML docs, and init properties across service layer ([0cfc176](https://github.com/st0o0/Flickr.Net/commit/0cfc17645b6fb80897ae70f712c43386fefb4acb))
* replace Newtonsoft.Json with native System.Text.Json XML-to-JSON conversion ([c1f70ac](https://github.com/st0o0/Flickr.Net/commit/c1f70ac838ff645744eb8e458c029c5e54483aae))
* seal converters/exceptions, fix JsonException types, modernize SafeNativeMethods removal ([70fac42](https://github.com/st0o0/Flickr.Net/commit/70fac421ccf50f1d57b20db395a66c9474e3ef62))
* use init-only properties, XML docs, nullable annotations, and sealed types on entities ([1b2894c](https://github.com/st0o0/Flickr.Net/commit/1b2894ce8e5ed043c015152e72ace4089c6fb1ca))

## [0.4.0](https://github.com/st0o0/Flickr.Net/compare/v0.3.6...v0.4.0) (2026-09-23)


### ⚠ BREAKING CHANGES

* modernize DI, HttpClient, caching and rename Flickr to FlickrClient

### Features

* add global.json with SDK roll-forward and MTP runner ([33c8063](https://github.com/st0o0/Flickr.Net/commit/33c80632c966561668c13d49509276f1bf309d32))
* decouple release-please from build workflow ([940126d](https://github.com/st0o0/Flickr.Net/commit/940126d34a9e82dcc5d81165cbcfa40d2d3c3350))
* modernize DI, HttpClient, caching and rename Flickr to FlickrClient ([962378e](https://github.com/st0o0/Flickr.Net/commit/962378ed33293686276ac4acff8049f95d903b0d))


### Bug Fixes

* remove pull_request trigger from CodeQL ([9ba5b40](https://github.com/st0o0/Flickr.Net/commit/9ba5b40dab467122c64af2e9a86beb6cef4ed1db))
* remove top-level permissions restriction breaking release-please ([b6845d2](https://github.com/st0o0/Flickr.Net/commit/b6845d28aecaab2b91b5fdd4cd072b6270878674))


### Documentation

* align README badges ([5017b06](https://github.com/st0o0/Flickr.Net/commit/5017b065b03300e2c3d470a8224343885767f95f))
* fix migration version to v0.4.0 (pre-1.0 semver) ([6449f12](https://github.com/st0o0/Flickr.Net/commit/6449f12fb0f478f0ef01f1d84c2bb52f2afab1b5))
* update README for v2.0 API with DI, FlickrClient and HybridCache ([e38e18f](https://github.com/st0o0/Flickr.Net/commit/e38e18fd9ea81a1d54e30bde2cfc22f4ed2e11fb))


### Refactoring

* Adjust JSON parsing for number formats ([daf3723](https://github.com/st0o0/Flickr.Net/commit/daf3723d230b08440bbdba398f55ed33d06e0ee6))
* migrate to shared reusable workflows ([8794735](https://github.com/st0o0/Flickr.Net/commit/8794735440bd8f9e7692ea0cca2ff7f6f12d68e3))
* rename CI jobs for cleaner GitHub check names ([ed1a291](https://github.com/st0o0/Flickr.Net/commit/ed1a2914ebc8827e6929fcfd1a390db14458282a))
* replace CodeQL with Trivy filesystem scan ([2821fc7](https://github.com/st0o0/Flickr.Net/commit/2821fc7e107aac38288df23e604fc618c0b2112f))
