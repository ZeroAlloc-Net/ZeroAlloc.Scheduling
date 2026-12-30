# Changelog

## [3.0.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v3.0.4...v3.0.5) (2026-12-30)


### Bug Fixes

* requeue a finished recurring run on InMemory and Redis as a one-off next to a live one ([#670](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/670)) ([61b71bd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/61b71bdbd5e4e98c3519e9617f1ac5839bee6d9f))


### Performance Improvements

* forward the executor task and trim completion statements ([#654](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/654)) ([76c307e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/76c307e23200d986fc9762985a8ca44f9389198c))

## [3.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v3.0.3...v3.0.4) (2026-12-18)


### Bug Fixes

* **deps:** split .NET runtime packages per target framework ([87fb0ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/87fb0acc14bb9189aeef436cee15698bbbaa493d))

## [3.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v3.0.2...v3.0.3) (2026-11-28)


### Bug Fixes

* depend on ZeroAlloc.ORM 2.17.3 and AdoNet.Async.Adapters 1.6.2 in Scheduling.Orm ([#629](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/629)) ([c9bbc8e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c9bbc8ea707de4d22361efeb79f89311b531068e))

## [3.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v3.0.1...v3.0.2) (2026-11-23)


### Bug Fixes

* depend on maintenance patches whose generators load on SDK 10.0.1xx ([#621](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/621)) ([acbb906](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/acbb906ff437390cd7e2d2dcafd7cd9c40c852fc))

## [3.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v3.0.0...v3.0.1) (2026-11-22)


### Bug Fixes

* build the generator against Roslyn 5.0 so every .NET 10 SDK loads it ([#615](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/615)) ([d8a456b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d8a456b73c088e67385c705babcd5b657ac084bd))

## [3.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.6.0...v3.0.0) (2026-11-21)


### ⚠ BREAKING CHANGES

* net8.0 and net9.0 assets are no longer shipped, so applications must move to .NET 10 or .NET 11; the EF Core schema adds the unique index UX_ScheduledJobs_LiveRecurring, so a database created by 2.x must delete duplicate live runs of recurring jobs and then add the index; on EF Core, requeuing a finished recurring run while the job has a live run now clears its cron expression so it runs once as a one-off; a recurring seed or successor that loses a race is skipped instead of added. See the Behaviour change section of PR 607 and docs/migrating-to-v3.md for the migration steps.

### Features

* target net10.0 and net11.0, drop net8.0 and net9.0 ([2278b65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2278b65699e2aac34f516a24b8b7dac9f2e047a4))


### Bug Fixes

* keep one live run per recurring job on the EF Core store, through a filtered unique index that skips a duplicate seed or successor ([2278b65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2278b65699e2aac34f516a24b8b7dac9f2e047a4))
* requeue a finished recurring run on the EF Core store as a one-off while its next occurrence is live ([2278b65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2278b65699e2aac34f516a24b8b7dac9f2e047a4))

## [2.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.5.0...v2.6.0) (2026-11-21)


### Features

* re-seed recurring jobs every ClaimTimeout while the host runs ([9cadf87](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9cadf87bbee1af4926d0fdec0021c480423c3a45)), closes [#602](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/602)

## [2.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.4.2...v2.5.0) (2026-11-21)


### Features

* claim a run left Running again after SchedulingOptions.ClaimTimeout ([0a478cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0a478cca823ae52b7822be9e70d0aafeb9bf04e9))


### Bug Fixes

* schedule the next occurrence of a dead-lettered recurring job ([0a478cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0a478cca823ae52b7822be9e70d0aafeb9bf04e9))

## [2.4.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.4.1...v2.4.2) (2026-11-21)


### Bug Fixes

* **generator:** document the generated registration class and method ([ee83ebc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ee83ebcb76befa0a4e08d41e6652768a0e890302))
* **generator:** give the registration of an internal job internal access ([ee83ebc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ee83ebcb76befa0a4e08d41e6652768a0e890302))
* **generator:** resolve the store of the recurring seed in a scope of its own ([ee83ebc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ee83ebcb76befa0a4e08d41e6652768a0e890302))

## [2.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.4.0...v2.4.1) (2026-11-21)


### Bug Fixes

* load the generator on .NET 10 and keep one run per recurring job in the ORM store ([d09a693](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d09a6938db6fac07effe126b9cfc147255c8ee30))

## [2.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.3.2...v2.4.0) (2026-11-20)


### Features

* **orm:** add a WithOrm overload that takes a DI connection key ([1c85847](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1c858477f31584e2169244131e03e2ceb12e1c66))

## [2.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.3.1...v2.3.2) (2026-11-16)


### Bug Fixes

* embed PDBs so Go to Definition shows the package source ([#575](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/575)) ([22c00ad](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/22c00ad30f8e0658777c3907ac2c47c798d1e1ed))

## [2.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.3.0...v2.3.1) (2026-11-12)


### Documentation

* add context7.json to claim the library on Context7 ([#541](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/541)) ([5fec8e5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5fec8e5488ebaa2a8c2e16715e1a3f1bcc53196f))

## [2.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.14...v2.3.0) (2026-11-11)


### Features

* add .NET 11 support ([#543](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/543)) ([fba6b77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fba6b77f1766aff82b2ca13e02f0eb8be63ea87c))

## [2.2.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.13...v2.2.14) (2026-10-29)


### Bug Fixes

* require ZeroAlloc.Collections 1.2.5 so InMemoryJobStore cannot overflow its probe index ([#511](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/511)) ([1ed0e8b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1ed0e8ba706711b8c8c8834cf2e15c472adeacbb))

## [2.2.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.12...v2.2.13) (2026-10-21)


### Documentation

* re-run the benchmarks pinned, with three launches ([#478](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/478)) ([d44ba25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d44ba25fd0a45eb00d0695e0a7be90811462e32a))

## [2.2.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.11...v2.2.12) (2026-10-18)


### Tests

* claim worker allocation test entries as the gate needs them ([#467](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/467)) ([2cc97ff](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2cc97ff8436e788b67bbc5297ce0cd054fdf8462))
* count the allocation gate's calls instead of assuming two warmups ([#461](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/461)) ([9a319d4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9a319d4c5d4883f0d9708ad882f2b82259f7b974)), closes [#460](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/460)

## [2.2.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.10...v2.2.11) (2026-10-16)


### Documentation

* document the zeroalloc.orm job store ([#448](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/448)) ([e2d9eb4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/e2d9eb42082d5a40ea41f8e0efc0c480c8a67454)), closes [#441](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/441)
* rewrite the readme as a product page ([#440](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/440)) ([0dbdf37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0dbdf37efc9babc37bbbe2562910c59f334bf81e))

## [2.2.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.9...v2.2.10) (2026-10-15)


### Documentation

* fix scheduling readme sample and package list ([#423](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/423)) ([59391f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/59391f21611089b65cb31e50647ebefae1b679c1))
* re-run the coravel comparison on coravel 6.0.2 ([#428](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/428)) ([ca7b711](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ca7b711c60e9533283ade7a9bd5c66e992560c90)), closes [#421](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/421)


### Tests

* move hand-rolled GC allocation checks onto AllocationGate ([#427](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/427)) ([20f3627](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/20f36279833c7059e6b6781d5aecac93adff1b17)), closes [#422](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/422)
* pin patched system.security.cryptography.pkcs for cve-2026-84008 ([#425](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/425)) ([7dea2e0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7dea2e04db17a16be55837b4f7d5e809add7a0d5))

## [2.2.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.8...v2.2.9) (2026-10-12)


### Chores

* **deps:** update dependency zeroalloc.collections to 1.2.1 ([#384](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/384)) ([6c4ffb5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6c4ffb518e72395ff146c2ade9e31942038a18c6))
* **deps:** update dependency zeroalloc.telemetry to 1.12.2 ([#410](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/410)) ([3fc81f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3fc81f01efcef5f2f06786d5c1040373321c84b5))

## [2.2.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.7...v2.2.8) (2026-10-12)


### Chores

* **deps:** drop leftover NetFabric.Hyperlinq.Analyzer config ([#407](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/407)) ([f5b125a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f5b125af8b43dc0d7b9a668c321444b2f2db097c))
* **deps:** update dependency meziantou.analyzer to 3.0.296 ([#395](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/395)) ([0dcd77f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0dcd77f2bfb3916499ebf08147cc715df5bc25c6))
* **deps:** update dependency zeroalloc.telemetry to 1.12.1 ([#390](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/390)) ([3eb703c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3eb703cacdb407431ab225c16044d38e0d8949ee))
* **deps:** update zeroalloc.orm to 2.3.0 ([#401](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/401)) ([4ea0f64](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4ea0f641f297f00ee866280ea0bcfe0624e7990d))
* **deps:** update zeroalloc.outbox to 4.4.3 ([#406](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/406)) ([d5c6c4c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d5c6c4c9964dfac537082e0df30646643396e259))

## [2.2.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.6...v2.2.7) (2026-10-11)


### Performance

* read job payloads through the generic dispatcher overload ([#400](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/400)) ([a9a628f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a9a628f0c5c4eb061446303a12fe1f56481d84ad)), closes [#394](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/394)
* require ZeroAlloc.Serialisation 2.8.1 so a null struct job still throws ([#403](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/403)) ([13285f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/13285f19e2fbaf1f0b4c2331375ec42171c3c211))


### Chores

* **deps:** update dependency testcontainers.mssql to 4.16.0 ([#404](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/404)) ([fa584b6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fa584b6ad63a6c6187fc4b2f4cf342b919ae0f50))
* **deps:** update dependency zeroalloc.mediator to 6.5.0 ([#398](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/398)) ([b1785fa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b1785fad9519ab8ddbe90e73f14fea07530b5001))
* **deps:** update dependency zeroalloc.resilience to 3.3.2 ([#381](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/381)) ([e96b7b3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/e96b7b320f1973ad05015eee212e118142e6159b))
* **deps:** update dependency zeroalloc.statemachine to 1.6.3 ([#388](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/388)) ([bf5f519](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bf5f5198fd22697e6858fc140e8a3562cd535ffc))
* **deps:** update redis docker tag to v8 ([#402](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/402)) ([5d9f268](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5d9f26817a384b5ebc665ee08c9a2711b94708e2))
* **deps:** update zeroalloc.outbox to 4.4.2 ([#392](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/392)) ([7bb818c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7bb818cce8ab2e7b70c8702ed8bb38726dc00d44))
* **deps:** update zeroalloc.valueobjects to 2.1.1 ([#396](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/396)) ([d5155da](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d5155da9238998e6ebd01786dbc2c5fce36b3b54))

## [2.2.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.5...v2.2.6) (2026-10-11)


### Performance

* serialize job payloads into a reused buffer writer ([#393](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/393)) ([bb6c32b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bb6c32be4ac7f3b804b4758c0273bc3c6e46dfa7))


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.295 ([#389](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/389)) ([032f5ae](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/032f5aeeedd4811c7a437adedeecbd7b4db2614c))
* **deps:** update dependency zeroalloc.serialisation to 2.7.0 ([#387](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/387)) ([255f491](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/255f4916889f316493b32a85f56bceea2adb4fb5))

## [2.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.4...v2.2.5) (2026-10-11)


### Performance

* stop the worker allocating per job beyond the JobContext ([#380](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/380)) ([5b29764](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5b29764ce15994b0daf27404f9bf4da9699d7fc0)), closes [#377](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/377)


### Chores

* **deps:** update dependency adonet.async.adapters to 1.5.2 ([#383](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/383)) ([2001bf6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2001bf63222b959fa3e65e7b1fbafb48015b5711))
* **deps:** update dependency zeroalloc.mediator to 6.4.3 ([#385](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/385)) ([e1ed7ee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/e1ed7eee97b4d76a7d1a8c2da2b30e8c8b46d7b7))

## [2.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.3...v2.2.4) (2026-10-11)


### Performance

* poll only claimable jobs in InMemoryJobStore ([#378](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/378)) ([fc9739b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fc9739be3f3365b7b25ed76b48426d9f211a5252)), closes [#376](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/376)

## [2.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.2...v2.2.3) (2026-10-11)


### Chores

* **deps:** update dependency adonet.async.adapters to 1.5.1 ([#375](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/375)) ([f00558f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f00558f7153c50a9c9077a8f60ed879ab7bc8498))
* **deps:** update dependency zeroalloc.mediator to 6.4.1 ([#372](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/372)) ([cda0013](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cda0013d152eaa8bdfd69a692a9096163da45ef9))
* **deps:** update dependency zeroalloc.mediator to 6.4.2 ([#374](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/374)) ([c715f52](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c715f527ed13d45bdd424556d4396cd949ceb3d1))

## [2.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.1...v2.2.2) (2026-10-10)


### Chores

* **deps:** update dependency adonet.async.adapters to 1.5.0 ([#364](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/364)) ([d5dd52f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d5dd52f02d120bf2941d398ee695d5d86c9d4554))
* **deps:** update dependency zeroalloc.collections to 1.2.0 ([#358](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/358)) ([93a51da](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/93a51da2eff5d478a97d5b80b22e3c36e6d9f4d9))
* **deps:** update dependency zeroalloc.mediator to 6.4.0 ([#371](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/371)) ([e01d61b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/e01d61b3015d26403f49548a0691ea86f8506df2))
* **deps:** update dependency zeroalloc.serialisation to 2.6.0 ([#367](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/367)) ([2f40f65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2f40f6534d0a5cf0c45580f0054a9b1e8748addd))

## [2.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.2.0...v2.2.1) (2026-10-10)


### Chores

* **deps:** update dependency zeroalloc.valueobjects to 2.1.0 ([#368](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/368)) ([60de307](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/60de30710b3cdfd64a9bf37d212ea3fee6c7007f))
* **deps:** update dependency zeroalloc.valueobjects.efcore to 2.1.0 ([#365](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/365)) ([7ad3b14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7ad3b14b8143ccd91f7d82d89735ed9d36f84731))
* **deps:** update zeroalloc.outbox to 4.4.0 ([#369](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/369)) ([510a6f6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/510a6f64c40011b6595f207a99f8c2cf9fdcd2d3))

## [2.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.1.0...v2.2.0) (2026-10-10)


### Features

* make the Scheduling dashboard, EfCore and Resilience packages AOT-compatible ([#357](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/357)) ([288563c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/288563c021581054da4c35843fee79fd3c5c7d7a))


### Chores

* **deps:** update dependency zeroalloc.mediator to 6.3.0 ([#359](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/359)) ([b1dc6d9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b1dc6d9ad429c722cc5b3bed4573e0a1c20652cc))
* **deps:** update dependency zeroalloc.telemetry to 1.12.0 ([#361](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/361)) ([22fa9a9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/22fa9a94b696c6d0a0a442419434a45ef2b32717))
* **deps:** update dependency zeroalloc.testhelpers to 1.6.* ([#362](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/362)) ([fd1f0e7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fd1f0e7e1f4226de8ed8ea24a5f5deabef0987e9))
* **deps:** update zeroalloc.outbox to 4.3.0 ([#363](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/363)) ([4a3cfb3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4a3cfb3cbab82dd55a123529fcbc424ef0b43ba7))

## [2.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.17...v2.1.0) (2026-10-10)


### Features

* mark the clean Scheduling packages as AOT-compatible ([#354](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/354)) ([65b82ef](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/65b82ef1645627c23f68b829c57810d4f8eaecb7))


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.11.0 ([#355](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/355)) ([09c8d1d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/09c8d1d65b9d32bbda232bec0958c5dd0ca9c95a))

## [2.0.17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.16...v2.0.17) (2026-10-10)


### Chores

* **deps:** update dependency zeroalloc.mediator to 6.2.0 ([#352](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/352)) ([2bb9f62](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2bb9f6255bd40b509ce866ecb53f95cbcd44ea69))

## [2.0.16](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.15...v2.0.16) (2026-10-09)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.8.0 ([#349](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/349)) ([4c843a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4c843a2a7099eaef05f8d707712e16ec0d50f84b))
* **deps:** update dependency zeroalloc.analyzers to 1.9.0 ([#351](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/351)) ([b060751](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b060751ad4f57cd729977fe595f00624e412efe5))

## [2.0.15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.14...v2.0.15) (2026-10-09)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.7.0 ([#347](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/347)) ([a29cca5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a29cca5d1e6afba56dcf2d0c8b0d511329dd66d8))

## [2.0.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.13...v2.0.14) (2026-10-07)


### Chores

* **deps:** update dependency roslynator.analyzers to 5.0.1 ([#345](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/345)) ([c4f15b2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c4f15b29a0221a3c4a4eda50c655ec1d7fabe2b6))

## [2.0.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.12...v2.0.13) (2026-10-07)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.294 ([#343](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/343)) ([920fd71](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/920fd71f009cf9b631c7663c41fcd337ec90de77))

## [2.0.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.11...v2.0.12) (2026-10-05)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.292 ([#341](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/341)) ([f159f0f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f159f0fbdc35aadb5ce637f9adf63cc94e355571))

## [2.0.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.10...v2.0.11) (2026-10-04)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.291 ([#339](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/339)) ([48c6412](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/48c64123a829641eb8a26b84d3ab68b15c59bc84))

## [2.0.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.9...v2.0.10) (2026-10-03)


### Chores

* **deps:** update dependency microsoft.data.sqlclient to 7.1.1 ([#337](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/337)) ([d7c3a71](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d7c3a71ae29bcd1ca6f3a0e3475639fb54b3226b))

## [2.0.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.8...v2.0.9) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.mediator to 6.1.1 ([#335](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/335)) ([8ba8740](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/8ba87400557b16592be7c7403f4cd25d8a32a2fd))

## [2.0.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.7...v2.0.8) (2026-10-02)


### Chores

* **deps:** update zeroalloc.orm to 2.2.0 ([#322](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/322)) ([9a1823d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9a1823d461fda81e7839aaac0c339cd103240a9a))

## [2.0.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.6...v2.0.7) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.testhelpers to 1.5.* ([#332](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/332)) ([bb52c37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bb52c373d463ee80ab2e1811933be01cf3c8adf2))

## [2.0.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.5...v2.0.6) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.mediator to 6.1.0 ([#312](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/312)) ([7a092a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7a092a2dfa14a1662f62c64f0f9c57b73fbfd47b))
* **deps:** update dependency zeroalloc.telemetry to 1.11.0 ([#328](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/328)) ([38caeed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/38caeed9fe61a09977c2b94c32d4f4b85cb1b204))

## [2.0.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.4...v2.0.5) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.collections to 1.1.11 ([#323](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/323)) ([199bb74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/199bb74d109671439d8fcf89926d8c91303ee6c3))
* **deps:** update dependency zeroalloc.resilience to 3.3.1 ([#324](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/324)) ([7685198](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7685198a7708ab47d8071db8b104e4447a3cb12e))

## [2.0.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.3...v2.0.4) (2026-10-02)


### Chores

* **deps:** update dependency zeroalloc.serialisation to 2.5.1 ([#313](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/313)) ([4da3d5d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4da3d5de1812b7b3a9770ec568915c522f130b53))
* **deps:** update dependency zeroalloc.statemachine to 1.6.2 ([#325](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/325)) ([5b9b4e7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5b9b4e7f504033a289dd21e725f501d331df3964))
* **deps:** update dependency zeroalloc.testhelpers to 1.4.* ([#329](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/329)) ([3ae116e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3ae116e218d5a582be6611e99ddc2bb7ff9867b1))
* **deps:** update zeroalloc.outbox to 4.2.0 ([#321](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/321)) ([fbf0443](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fbf0443e07cc6aa0d807d85221806797f3f8ecab))
* **deps:** update zeroalloc.valueobjects to 2.0.12 ([#326](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/326)) ([0b61ae4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0b61ae4410026c42e17208b5c03adf76a2a80bf8))

## [2.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.2...v2.0.3) (2026-09-30)


### Bug Fixes

* name generated files after the job's namespace and containing types ([#318](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/318)) ([2cf14bf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2cf14bfa649437bc0103530194390daf59a89e77)), closes [#315](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/315)
* report jobs whose generated file names differ only in case as ZASCH013 instead of failing the generator ([#317](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/317)) ([2b0ccca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2b0ccca1964e63e55d7c12a05bc56a93b8167c20))
* report nested and generic [Job] types as ZASCH012 instead of generating code that does not compile ([#316](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/316)) ([2b0ccca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2b0ccca1964e63e55d7c12a05bc56a93b8167c20))


### Chores

* **deps:** update zeroalloc.valueobjects to 2.0.11 ([#311](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/311)) ([8d5a4ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/8d5a4ac9a1fdcedd55c95e950f7026e0855698c4))

## [2.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.1...v2.0.2) (2026-09-29)


### Chores

* **deps:** update dependency zeroalloc.collections to 1.1.10 ([#305](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/305)) ([3580251](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3580251cec3a4121edaab815187ac2e48b31b9e0))
* **deps:** update dependency zeroalloc.mediator to 6.0.1 ([#303](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/303)) ([d5141b5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d5141b5f42d3589917264d453efcd79c15d3a70d))
* **deps:** update dependency zeroalloc.mediator to 6.0.2 ([#306](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/306)) ([22376cb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/22376cb4dbea2c5e1999a696abfd29ecd5244c2d))
* **deps:** update dependency zeroalloc.serialisation to 2.4.6 ([#307](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/307)) ([5a3560d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5a3560d55eb16ff4d19d87aacf28b1be20365795))
* **deps:** update dependency zeroalloc.statemachine to 1.6.1 ([#308](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/308)) ([7f855c7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7f855c7969cea1397734159b68a810abf259b00a))
* **deps:** update zeroalloc.orm to 2.1.1 ([#309](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/309)) ([376eeef](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/376eeeff9d2437a1256f03e914c5e662d269c7d8))
* **deps:** update zeroalloc.outbox to 4.0.1 ([#310](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/310)) ([7b8d94b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7b8d94bc81a7e3639314941135e8ad014ed258ab))

## [2.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v2.0.0...v2.0.1) (2026-09-28)


### Bug Fixes

* generate a partial job whose other part has an attribute instead of reporting ZASCH011 against itself ([13fc154](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/13fc154bb3945f8d754c3ab6455a3f6e694ed515))
* mark released analyzer rules and public api as shipped and automate the move ([#299](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/299)) ([63a6373](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/63a63730e8272c01650a255158d8ac399583076c))
* report ZASCH diagnostics at a source location that #pragma can suppress ([13fc154](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/13fc154bb3945f8d754c3ab6455a3f6e694ed515))


### Tests

* run the test projects against ZeroAlloc.Mediator 6.0.0 ([#297](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/297)) ([af22be2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/af22be22766b394a1c5e48f0844a93cf0441824d))


### Build System

* pack the source generator from GetTargetPath instead of a bin path ([#298](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/298)) ([9800f91](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9800f916a80e82f787acc0bd0f56070c51c225fd))
* stop suppressing RS0026 now that the public api is shipped ([#301](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/301)) ([74557a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/74557a3a4403e60950f3d524d1e61fe84ec0dff9))


### Chores

* **deps:** update dependency zeroalloc.collections to 1.1.9 ([#285](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/285)) ([ec1760c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ec1760c38c883b785ccfc51b3e82a85a20742c66))
* **deps:** update dependency zeroalloc.resilience to 3.3.0 ([#286](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/286)) ([7cf9835](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7cf9835c6e6c039ca9acd7d88b19f223302fabcb))
* **deps:** update dependency zeroalloc.statemachine to 1.6.0 ([#292](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/292)) ([ad0b7dd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ad0b7dd54c6078e8525e751036031fb228c55282))
* **deps:** update dependency zeroalloc.telemetry to 1.7.0 ([#293](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/293)) ([6114bc5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6114bc53139d65a06295946869b72a9ceda64e58))
* **deps:** update zeroalloc.orm to 2.1.0 ([#294](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/294)) ([7f1016b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7f1016ba4c1afac9c218205b74de991b4ecb6fcf))

## [2.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.11...v2.0.0) (2026-09-27)


### ⚠ BREAKING CHANGES

* ISchedulingBuilder.WithMediator() is removed. It did nothing; delete the call. See docs/migrating-to-v2.md.
* a job type whose name ends in Job registers with Add{Name}Job instead of Add{Name}JobJob, and the new error ZASCH011 reports two jobs in one namespace that map to the same generated name. See docs/migrating-to-v2.md.
* AddScheduling no longer falls back to reflection-based JSON; call services.AddSerializerDispatcher for the AOT-safe serializer or chain WithSystemTextJsonSerializer, otherwise the host fails to start. DefaultJobSerializer is renamed SystemTextJsonJobSerializer. ZeroAlloc.Scheduling.EfCore requires ZeroAlloc.Outbox 4.0, whose AddOutbox also needs an explicit serializer. The obsolete 1.x DI aliases ZASCH001-ZASCH006 and the generated IServiceCollection Add{Job}Job alias ZASCH010 are removed. See docs/migrating-to-v2.md.

### Features

* AddScheduling is trim- and AOT-safe and WithSystemTextJsonSerializer is the reflection opt-in ([f659397](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f6593973bd300c37660be81cfe19e1d25ebb7285))
* remove WithMediator, a no-op kept for source compatibility ([69aa2e5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/69aa2e55268c0560249a734206d151826e91103f))
* ship Scheduling 2.0 with explicit serializers, ZeroAlloc.Outbox 4.0 and no 1.x aliases ([f659397](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f6593973bd300c37660be81cfe19e1d25ebb7285))
* stop doubling the Job suffix in generated registration names ([b7b8662](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b7b8662216719927f6db8cfb222c502415ce3237))


### Bug Fixes

* drop stale trim and AOT attributes from WithOutboxWriter and the outbox job writer ([f659397](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f6593973bd300c37660be81cfe19e1d25ebb7285))

## [1.4.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.10...v1.4.11) (2026-09-27)


### Build System

* fail pack when no release version is supplied ([#281](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/281)) ([af4bc96](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/af4bc9696f901cf285ff9c1fc51b857aee8c61d8))


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.290 ([#270](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/270)) ([87aba96](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/87aba96f11b2a7d1b36715c62dc75527759bdea6))
* **deps:** update dependency zeroalloc.resilience to 3.2.0 ([#275](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/275)) ([f873133](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f873133daa70e5c4c25e2cd1ff68f41745717410))
* **deps:** update dependency zeroalloc.serialisation to 2.4.5 ([#271](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/271)) ([bf533b1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bf533b1961b470e8c567c7cf90fc0b794b6709cb))
* **deps:** update dependency zeroalloc.telemetry to 1.6.4 ([#272](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/272)) ([97244de](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/97244defb53c81b7b0c5d0a8374c9ef376170ae5))
* **deps:** update zeroalloc.orm to 2.0.1 ([#273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/273)) ([22a4af7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/22a4af7f9937400164b556f28f3a9d72c4483d32))
* **deps:** update zeroalloc.valueobjects to 2.0.10 ([#274](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/274)) ([798d5b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/798d5b844526265f877a70a9d0e4179e76184b7a))
* remove ErrorProne.NET, enforce readonly structs with IDE0250/IDE0251 ([#280](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/280)) ([8ed527a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/8ed527adc6ee1758d3383390d703512ed4c6d42e))

## [1.4.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.9...v1.4.10) (2026-09-26)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.279 ([#264](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/264)) ([0a46aed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0a46aed6c708387c7228e1e5309e4d8d99cb979a))
* **deps:** update dependency meziantou.analyzer to 3.0.283 ([#269](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/269)) ([fc6cb3d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fc6cb3d5078b83e0783fa9ff203bd25e4f127f5a))
* **deps:** update dependency stackexchange.redis to 3.3.1 ([#262](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/262)) ([eacf78c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/eacf78c52aee93eecda3761b0ceded2482d6463d))
* **deps:** update dependency zeroalloc.analyzers to 1.5.4 ([#263](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/263)) ([6f51b48](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6f51b48c32a0bfd47ee7bc62bcf15acab95625c2))
* **deps:** update dependency zeroalloc.collections to 1.1.8 ([#265](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/265)) ([4be4f2f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4be4f2fba79bf6760fecaf886df7d83cd5dcfb64))
* **deps:** update dependency zeroalloc.outbox to 2.7.2 ([#266](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/266)) ([364e891](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/364e89109240eab304d0d3fa3b3cf069f1127d4b))
* **deps:** update zeroalloc.orm to v2 ([#267](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/267)) ([46c2712](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/46c2712101b730fcf37703a6260680a9aeec2859))

## [1.4.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.8...v1.4.9) (2026-09-25)


### Chores

* **deps:** update dependency zeroalloc.analyzers to 1.5.3 ([#254](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/254)) ([66ce774](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/66ce774534ca21ef212775d8553a80dc265b4694))
* **deps:** update dependency zeroalloc.mediator to 5.1.5 ([#245](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/245)) ([14627b4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/14627b4f480be4b6586b82c91b59db616477d5d5))
* **deps:** update dependency zeroalloc.resilience to v3 ([#261](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/261)) ([2d1eb7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2d1eb7fa605f15e3a9677e0483fd1734f51fe443))
* **deps:** update dependency zeroalloc.statemachine to 1.5.4 ([#248](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/248)) ([cb42704](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cb42704a04ef2f27baf578354b553924ca228633))
* **deps:** update zeroalloc.orm to 1.7.1 ([#251](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/251)) ([0671bc8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0671bc85bb94d75b2f8136c49ab2545eb2df78da))

## [1.4.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.7...v1.4.8) (2026-09-25)


### Bug Fixes

* drop the unused retry attribute from IJobTypeExecutor ([#259](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/259)) ([974efdc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/974efdc3e9501fc212f13de0bdcbc2a11a124466))


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.270 ([#257](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/257)) ([d47d665](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d47d6652dfdb37f6ce1dbe346c586839919b7c40))
* **deps:** update dependency zeroalloc.resilience to v2 ([#247](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/247)) ([5510def](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5510defcc7f3b636b8683b6e11a17992cf3f636f))

## [1.4.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.6...v1.4.7) (2026-09-25)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.268 ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/253)) ([93bb129](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/93bb129203d2269b4bd91166c54cd78a53fd03ff))
* **deps:** update dependency zeroalloc.outbox to 2.7.1 ([#255](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/255)) ([cd0515f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cd0515f3652220d597b624a04a0a0011bbde2931))

## [1.4.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.5...v1.4.6) (2026-09-24)


### Chores

* **deps:** update dependency zeroalloc.telemetry to 1.6.3 ([#249](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/249)) ([18b46d2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/18b46d25e2d6cd6ea29b858e3e3433a7c2fabdd7))
* **deps:** update zeroalloc.valueobjects to 2.0.9 ([#252](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/252)) ([85782a9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/85782a952f31d8ea81f176a4f586cf261d42d4a3))

## [1.4.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.4...v1.4.5) (2026-09-24)


### Chores

* **deps:** update dependency zeroalloc.collections to 1.1.7 ([#244](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/244)) ([29bd674](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/29bd674b55fef157b3250bb7965eddd899eeab74))
* **deps:** update dependency zeroalloc.serialisation to 2.4.4 ([#246](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/246)) ([46186c9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/46186c90d9514cb4e23aec600d4e739ada8f60e5))
* let renovate update first-party zeroalloc packages ([#241](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/241)) ([6b5c376](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6b5c376ed05132fa411a6efac0abc9e73fc088ce))

## [1.4.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.3...v1.4.4) (2026-09-24)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.267 ([#240](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/240)) ([2c10114](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2c101149040bcd79f3b61a423ea47beab8c404cc))

## [1.4.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.2...v1.4.3) (2026-09-24)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.266 ([#238](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/238)) ([568161a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/568161a45b0c5953bdfc9f589b169c96b5f5e106))

## [1.4.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.1...v1.4.2) (2026-09-23)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.264 ([#236](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/236)) ([52d3baf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/52d3baf508c53bd3fc4125e44fb0f359393cc901))

## [1.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.4.0...v1.4.1) (2026-09-22)


### Chores

* **deps:** update dependency microsoft.data.sqlclient to v7 ([#233](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/233)) ([7589f5f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7589f5fdcdb682383ec7f07801ee6460aae204e7))

## [1.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.3.0...v1.4.0) (2026-09-22)


### Features

* support SQL Server in ZeroAlloc.Scheduling.Orm ([#230](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/230)) ([0809350](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/080935030b6c1c7f5dbb2a755c28c1d166d3b03d))

## [1.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.58...v1.3.0) (2026-09-22)


### Features

* add ZeroAlloc.Scheduling.Orm job store ([#223](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/223)) ([e2872fd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/e2872fd27b31d911edd15ed8db2c281e28489a12))


### Bug Fixes

* claim jobs by token so concurrent pollers cannot share a job ([#228](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/228)) ([28a3574](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/28a3574f1eac616dae23dff1ef744822d09e846c))

## [1.2.58](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.57...v1.2.58) (2026-09-22)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.262 ([#225](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/225)) ([630cdbe](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/630cdbe43bc7c10abc959635ab932441473a6999))

## [1.2.57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.56...v1.2.57) (2026-09-21)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.260 ([#221](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/221)) ([d511854](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d511854e23bacff8fddab9b08c5720b4b5b4cb5e))

## [1.2.56](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.55...v1.2.56) (2026-09-21)


### Chores

* **deps:** update dependency stackexchange.redis to 3.3.0 ([#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/219)) ([7f744c2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7f744c25686cce07dfe777e548e8ba4b112c5798))

## [1.2.55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.54...v1.2.55) (2026-09-20)


### Chores

* **deps:** update dependency stackexchange.redis to 3.2.15 ([#216](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/216)) ([d9a131c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d9a131c00096c8cb10d79033bf5adb7a5c09f9bd))

## [1.2.54](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.53...v1.2.54) (2026-09-20)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/213)) ([7047746](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7047746f2618908aa4218cff777f93c49ab3fe61))


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.401 ([#215](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/215)) ([c690241](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c690241b076318ba1f2743c129d369e188a29cce))

## [1.2.53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.52...v1.2.53) (2026-09-20)


### Bug Fixes

* stamp the assembly with the release version ([#211](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/211)) ([c6afd0c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c6afd0cf3c3da986e281d909f541559a2ce7c96c))

## [1.2.52](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.51...v1.2.52) (2026-09-20)


### Bug Fixes

* declare current sibling package versions ([#210](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/210)) ([29b00d1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/29b00d10d94c91e356eead7ef8be446a1514b297))


### Chores

* **deps:** update actions/upload-artifact action to v7 ([#206](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/206)) ([701bd3c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/701bd3cb9433f902464a8c501c3791f612eb59fd))
* stop cutting a release for CI-only commits ([#207](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/207)) ([329fbb2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/329fbb21cf377d7998fbbb8ffbed39fb3ecc9e2d))

## [1.2.51](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.50...v1.2.51) (2026-09-20)


### Chores

* replace Verify with ZeroAlloc.TestHelpers.GeneratorSnapshot ([#202](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/202)) ([3a2b689](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3a2b6898f13b142be4d0280a3a0d04bcdfcdc67f))

## [1.2.50](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.49...v1.2.50) (2026-09-19)


### Bug Fixes

* **ci:** stamp the assembly version when publishing from a manifest ([#200](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/200)) ([b200296](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b2002969975b2d4239d929bb26555bc5e9adcb11))

## [1.2.49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.48...v1.2.49) (2026-09-18)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.259 ([#197](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/197)) ([51c5025](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/51c5025211772553b567cb77d7a1c131ec02e293))
* **deps:** update dependency microsoft.net.test.sdk to 18.10.1 ([#198](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/198)) ([1fa62d1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1fa62d15f07b4cc2b3558bc9dcdb6f3618800a35))

## [1.2.48](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.47...v1.2.48) (2026-09-18)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.258 ([#195](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/195)) ([45c3864](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/45c3864390cda340e1fe352983f2019a08045717))

## [1.2.47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.46...v1.2.47) (2026-09-16)


### Chores

* **deps:** update dependency stackexchange.redis to 3.2.1 ([#193](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/193)) ([f107704](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f107704171d6893de6157e979053950e2b83b4c2))

## [1.2.46](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.45...v1.2.46) (2026-09-16)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.257 ([#191](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/191)) ([867e802](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/867e80204a4456c776daaa5755417cec8535c83e))

## [1.2.45](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.44...v1.2.45) (2026-09-15)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.253 ([#189](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/189)) ([317a14b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/317a14bd14ef52faf5ae5fa8b1691010ef77a46b))

## [1.2.44](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.43...v1.2.44) (2026-09-15)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.236 ([#186](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/186)) ([3770f44](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3770f44b47abb3c2101e7afe4058848a943ecbad))
* **deps:** update dependency meziantou.analyzer to 3.0.238 ([#188](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/188)) ([124b85b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/124b85b40b97d74d7dd62875984d975427746744))

## [1.2.43](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.42...v1.2.43) (2026-09-13)


### Chores

* **deps:** update dependency stackexchange.redis to 3.2.0 ([#184](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/184)) ([cc2c6c5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cc2c6c5a638b432817ff86712dba59e17adfdfc9))

## [1.2.42](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.41...v1.2.42) (2026-09-13)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.234 ([#182](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/182)) ([6008133](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6008133bf5db183c5253b9f6600269e8fcbd69c3))

## [1.2.41](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.40...v1.2.41) (2026-09-12)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to 18.10.0 ([#180](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/180)) ([12df095](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/12df095d38eac3e1ca69a64050e673943937cf48))

## [1.2.40](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.39...v1.2.40) (2026-09-12)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.231 ([#174](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/174)) ([deb424f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/deb424f9e1b755481dcf8ccb073064c3568eaa70))
* **deps:** update dependency microsoft.aspnetcore.components.web to 9.0.2* ([#175](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/175)) ([57cabfd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/57cabfd2e6cdcaa6a24d77902e0ed92ddb2e6872))
* **deps:** update dependency microsoft.aspnetcore.mvc.testing to 10.0.12 ([#177](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/177)) ([978c6ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/978c6ed853bccf54195d053c845ee0e3cfde967c))
* **deps:** update microsoft.entityframeworkcore to 9.0.20 ([#178](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/178)) ([caec68a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/caec68a98f65a76118b467444c9df17e5d4016d0))
* **deps:** update microsoft.extensions to 10.0.12 ([#179](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/179)) ([1f831b7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1f831b72472759cfaf89e28f84dae9a547cd0611))

## [1.2.39](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.38...v1.2.39) (2026-09-11)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.401 ([#173](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/173)) ([0e8512e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0e8512e17d1f8df84168c40e638b23146f40c376))
* **deps:** update dependency meziantou.analyzer to 3.0.228 ([#171](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/171)) ([465d4af](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/465d4af2b9d9a46320e2cb760fb5fa4e545e22f8))

## [1.2.38](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.37...v1.2.38) (2026-09-10)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.224 ([#169](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/169)) ([d7850d8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d7850d8783676d7c388ec905cd4afe18c2bf17bc))

## [1.2.37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.36...v1.2.37) (2026-09-08)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.204 ([#166](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/166)) ([b19bd8c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b19bd8c9b21302d3cad6eb7dd46e1c2a8799d9bf))
* **deps:** update dependency meziantou.analyzer to 3.0.205 ([#168](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/168)) ([fcf25d3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fcf25d32203c2b6cf7fce9460bc3df1047aeb967))

## [1.2.36](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.35...v1.2.36) (2026-09-06)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.201 ([#163](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/163)) ([0e98ccb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0e98ccb92659ced5a074b4937b16b7d742a26497))
* **deps:** update dependency meziantou.analyzer to 3.0.203 ([#165](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/165)) ([b7e1364](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b7e1364678c969bad1ffd6b1b0e527cd04152d41))

## [1.2.35](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.34...v1.2.35) (2026-09-04)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.200 ([#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/161)) ([90fc217](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/90fc217f09ea8445339289732ef0c72ffe7dce0b))

## [1.2.34](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.33...v1.2.34) (2026-09-03)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.195 ([#159](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/159)) ([cb72ca5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cb72ca5aa8f17500dd8b7b38a19a13c6a7cadb20))

## [1.2.33](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.32...v1.2.33) (2026-09-02)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.194 ([#157](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/157)) ([fe9ed61](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fe9ed61736d424b9f1b94689019fc9368aa3d977))

## [1.2.32](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.31...v1.2.32) (2026-09-02)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.193 ([#155](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/155)) ([391d7a1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/391d7a1dc53cde738d7cb5797a48aaa7e6ee6ca1))

## [1.2.31](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.30...v1.2.31) (2026-09-01)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.191 ([#152](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/152)) ([89945aa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/89945aa13bd43ad02ed71b1208740ba8990a80ed))
* **deps:** update dependency meziantou.analyzer to 3.0.192 ([#154](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/154)) ([3ccd0b0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3ccd0b0994e2569442c674811cb953e06691c26e))

## [1.2.30](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.29...v1.2.30) (2026-08-31)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.190 ([#150](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/150)) ([1215f4b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1215f4b4853a915abe217f4d7f3d0f7b04b90051))

## [1.2.29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.28...v1.2.29) (2026-08-30)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.184 ([#147](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/147)) ([83ea6dd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/83ea6dd27569f0c1acb6cb83bcf312b2801b1645))
* **deps:** update dependency meziantou.analyzer to 3.0.189 ([#149](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/149)) ([85cedd3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/85cedd343494f2900afc69481fd5fe002213abc0))

## [1.2.28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.27...v1.2.28) (2026-08-30)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.178 ([#144](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/144)) ([0f3e13a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0f3e13a98df75638d1c5bad649dc14aad31c1974))
* **deps:** update dependency meziantou.analyzer to 3.0.182 ([#146](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/146)) ([9e23851](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9e23851491b0d7a8f20a10b9963c172c85fc35c4))

## [1.2.27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.26...v1.2.27) (2026-08-25)


### Chores

* **deps:** update dependency roslynator.analyzers to v5 ([#142](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/142)) ([73f7753](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/73f77539019d5f42607736712901c9a06c41f5c2))
* **deps:** update dependency stackexchange.redis to 3.1.31 ([#141](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/141)) ([201d07c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/201d07c47e2fefdd109f484b93dd9f7323f8eee5))

## [1.2.26](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.25...v1.2.26) (2026-08-24)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.176 ([#138](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/138)) ([a70432a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a70432add2f929037cde5b1294eba5adec9f2012))
* **deps:** update dependency meziantou.analyzer to 3.0.177 ([#140](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/140)) ([6fb6461](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6fb64617c843604aaca8879c99f611edc059e428))

## [1.2.25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.24...v1.2.25) (2026-08-23)


### Chores

* **deps:** update dependency awesomeassertions to 9.6.0 ([#137](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/137)) ([9819978](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9819978416aa5fb967a8a4450bef3637c9286ca6))
* **deps:** update dependency meziantou.analyzer to 3.0.173 ([#135](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/135)) ([614f68f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/614f68fd260191dc801ae2b3ee50509633e633bf))

## [1.2.24](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.23...v1.2.24) (2026-08-23)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.170 ([#133](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/133)) ([73842d5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/73842d5dec0457000f86d99922bd877e597018ce))

## [1.2.23](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.22...v1.2.23) (2026-08-22)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.167 ([#130](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/130)) ([3a32ac0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3a32ac068cff8c873abf154365a710e641b135a8))
* **deps:** update dependency meziantou.analyzer to 3.0.168 ([#132](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/132)) ([ea8d1fd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ea8d1fd487163e2453a7e40dde50b0fefd4e8541))

## [1.2.22](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.21...v1.2.22) (2026-08-22)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.164 ([#127](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/127)) ([2f59030](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2f59030f5cf74e1357c33c98a46aeba0348878c2))
* **deps:** update dependency meziantou.analyzer to 3.0.165 ([#129](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/129)) ([d91b5eb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d91b5eb73bca3521d3b3c0698dcd190197d13692))

## [1.2.21](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.20...v1.2.21) (2026-08-21)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.160 ([#123](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/123)) ([5c9dd6b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5c9dd6bf20e2c87cb4ed7832c33a754e9b2334a6))
* **deps:** update dependency meziantou.analyzer to 3.0.163 ([#126](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/126)) ([cf560fc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cf560fc95646d148a182593d741b727588adc067))
* **deps:** update microsoft.codeanalysis to 5.9.0 ([#124](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/124)) ([bb8ef14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bb8ef1449480872a47b14217d0285a9a1bb160ea))

## [1.2.20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.19...v1.2.20) (2026-08-20)


### Chores

* **deps:** update roslyn analyzers ([#121](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/121)) ([a96bf20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a96bf20475d6e5fe8391538520ceea2491358a44))

## [1.2.19](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.18...v1.2.19) (2026-08-19)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.157 ([#119](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/119)) ([c300f49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c300f496a2bd8c0e3b894e35edb539ead930fd1e))

## [1.2.18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.17...v1.2.18) (2026-08-18)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.154 ([#115](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/115)) ([02eabc1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/02eabc1b32c78ae918048358960e3dea92968b25))
* **deps:** update dependency meziantou.analyzer to 3.0.156 ([#117](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/117)) ([23ad201](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/23ad201bc32ab8d955e9d687d544ec65f3c8666b))
* **deps:** update dependency xunit.runner.visualstudio to v4 ([#118](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/118)) ([a89218e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a89218e0f33841ffce1d2822ad91920a79f344fc))

## [1.2.17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.16...v1.2.17) (2026-08-17)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.152 ([#111](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/111)) ([9c7d97f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9c7d97f4f67fe5b1ddc806f25cfe7ba1f784e2b1))
* **deps:** update dependency meziantou.analyzer to 3.0.153 ([#114](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/114)) ([74cdeb6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/74cdeb6c5be919a519af977baed001484cce3981))
* **deps:** update dependency microsoft.net.test.sdk to 18.9.0 ([#113](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/113)) ([9bbc159](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9bbc159ca54dbb03ffa7f211d9b91af9b75d97a7))

## [1.2.16](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.15...v1.2.16) (2026-08-15)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.151 ([#109](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/109)) ([761302c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/761302cc5184b1572f9b4c865a8c3ea2cb4a69b2))

## [1.2.15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.14...v1.2.15) (2026-08-15)


### Chores

* **deps:** update dotnet monorepo ([#105](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/105)) ([9ce527b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9ce527b6edde48726749adb53d1e1acd53144a2b))
* **deps:** update microsoft.entityframeworkcore to 9.0.19 ([#107](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/107)) ([f9ae998](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f9ae998aeace555c55f6534cc27429675dde8b07))
* **deps:** update microsoft.extensions to 10.0.11 ([#108](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/108)) ([81b3c3d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/81b3c3d04044d33d0547d4452c70afd3033669d7))

## [1.2.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.13...v1.2.14) (2026-08-14)


### Chores

* **deps:** update dependency dotnet-sdk to v10.0.400 ([#102](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/102)) ([f1162b2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f1162b21630a35df9c331c5f192849f4a727b81a))

## [1.2.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.12...v1.2.13) (2026-08-12)


### Chores

* **deps:** update roslyn analyzers ([#100](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/100)) ([c34924f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c34924f0ff79f33cee07e51804c52ef706f5ac4c))

## [1.2.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.11...v1.2.12) (2026-08-10)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.140 ([#98](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/98)) ([a49c3b1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a49c3b188684b1358aa086ac0e8bf65c9d571d76))

## [1.2.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.10...v1.2.11) (2026-08-09)


### Chores

* **deps:** update dependency stackexchange.redis to 3.1.13 ([#96](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/96)) ([ff4de98](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ff4de9863a6d679eb5034dac1be5c2da3029cfea))

## [1.2.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.9...v1.2.10) (2026-08-09)


### Chores

* **deps:** replace FluentAssertions with AwesomeAssertions ([#93](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/93)) ([d7e0d69](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d7e0d690d674682168d4b4e41dde1cbf318eb986))
* **deps:** update dependency stackexchange.redis to 3.1.11 ([#94](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/94)) ([cedbb75](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cedbb752e2a18c3f660cc8478e565a85ac2ec133))

## [1.2.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.8...v1.2.9) (2026-08-09)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.139 ([#91](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/91)) ([2ee5dee](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2ee5deeab4e92d163d82ad94d31e9f19ba6f7a65))
* **deps:** update microsoft.extensions to v10 ([#90](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/90)) ([89ad743](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/89ad7436640f2bf332dfbec8dd28bbf0b95bae2e))

## [1.2.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.7...v1.2.8) (2026-08-08)


### Chores

* **deps:** update dependency microsoft.net.test.sdk to v18 ([#81](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/81)) ([20f07be](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/20f07beab4c98109c3dfe05ceea673a24f2c56f7))
* **deps:** update dependency xunit.runner.visualstudio to v3 ([#86](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/86)) ([bc99d58](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bc99d5875ae61b67eb966c15934afb3ce76933f7))
* **deps:** update github actions ([#87](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/87)) ([04baa4f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/04baa4f487c240a32c5dc38e2bea672c695db3a3))
* **deps:** update microsoft.codeanalysis to v5 ([#88](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/88)) ([0e81698](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0e8169810a28677ed8131131d30a1272abeaea35))

## [1.2.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.6...v1.2.7) (2026-08-07)


### Chores

* **deps:** update dependency coravel to v6 ([#77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/77)) ([f586e2d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f586e2d8c79cfb2665fcac03e154701c91c5ee45))
* **deps:** update dependency fluentassertions to v8 ([#78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/78)) ([df0ee5e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/df0ee5efca3531f13c8b5e12f2e7f93fc37afbd0))

## [1.2.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.5...v1.2.6) (2026-08-07)


### Bug Fixes

* **ci:** remove the duplicate release workflow ([#76](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/76)) ([f1806e1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f1806e1d1d74931d676a7cbff89cbc426d1ab213))


### Chores

* **deps:** update dependency stackexchange.redis to 2.13.17 ([#74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/74)) ([f9f5c26](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f9f5c267367f90e8181272abdd3eb321ead9a707))
* **deps:** update dependency verify.xunit to 28.16.0 ([#75](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/75)) ([f97cb91](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f97cb912eb1ad5266c1dc2da86429bbbc8515cee))

## [1.2.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.4...v1.2.5) (2026-08-07)


### Chores

* **deps:** update dependency cronos to 0.13.0 ([#69](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/69)) ([555bf8f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/555bf8ff53c4cf6d5e39bfa4dd897a129470689d))
* **deps:** update dependency gitversion.tool to v6.8.2 ([#70](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/70)) ([d8d61d7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d8d61d71f85d31ac1cad8310ca7ab33c6874e477))

## [1.2.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.3...v1.2.4) (2026-08-07)


### Chores

* **deps:** update microsoft.entityframeworkcore to 9.0.18 ([#65](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/65)) ([4ec3379](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4ec33797ad4c9d223513b0a10a55f82c40b7660d))
* **deps:** update microsoft.extensions ([#66](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/66)) ([b27baeb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b27baeb4b74bcce04e12f68267211b9197a9d251))

## [1.2.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.2...v1.2.3) (2026-08-07)


### Chores

* **deps:** update dependency meziantou.analyzer to 3.0.138 ([#63](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/63)) ([f6d6547](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f6d65473286f50b39a9990a068daccaae65d8020))
* **deps:** update dotnet monorepo ([#64](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/64)) ([0dffd5c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0dffd5cd7ccede956d3c258cb0162b8cd4bdce77))

## [1.2.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.1...v1.2.2) (2026-08-07)


### Chores

* **renovate:** adopt the shared preset, drop the weekly window ([#59](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/59)) ([9db6273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9db62739d19c0b8f7d1e59a5e562a7e3691cba10))

## [1.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.2.0...v1.2.1) (2026-07-15)


### Chores

* **deps:** pin floating versions + fix SQLitePCLRaw CVE ([#57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/57)) ([a7509d6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a7509d6f1241821172df9475dfcb9c658200edf6))

## [1.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.1.4...v1.2.0) (2026-05-14)


### Features

* **benchmarks:** add Coravel + naive-Timer comparison ([#55](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/55)) ([484065e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/484065e59f919daad4a9e5e77a34b081e3ba8b14))

## [1.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.1.3...v1.1.4) (2026-05-12)


### Bug Fixes

* **readme:** absolute GitHub URLs so nuget.org links resolve ([#53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/53)) ([0c92e8d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0c92e8d568579514ab4d0485418010ad60d9dce0))

## [1.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.1.2...v1.1.3) (2026-05-07)


### CI

* add publish-from-manifest rescue workflow ([#51](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/51)) ([3d6caf8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3d6caf82e0e340240813c7a3b5d98e5f61395fbb))

## [1.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.1.1...v1.1.2) (2026-05-06)


### CI

* **release-please:** use RELEASE_PLEASE_TOKEN to trigger downstream CI ([#49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/49)) ([d948bd5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d948bd5a791a0e38a6c6f742a26fc12b8f534ae7))

## [1.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.1.0...v1.1.1) (2026-05-03)


### Bug Fixes

* **release-please:** drop pre-major flags (package is post-1.0) ([#45](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/45)) ([9a77df9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9a77df9b43b4b80d93039e92ff6f01e71dc6a8dc))


### CI

* bump release-please-action to [@v5](https://github.com/v5) ([#48](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/48)) ([98d54ed](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/98d54ed832b3e1c939015cc304a00be22845b0cd))
* remove auto-publish to nuget on every main push ([#47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/47)) ([ed547cc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ed547cc488ce17e8286ba37b695f5bf307605822))

## [1.1.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.0.3...v1.1.0) (2026-05-01)


### Features

* bundle source generator into ZeroAlloc.Scheduling package ([34f4916](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/34f49164cb2452967ae44c789070a6bf608ee67f))
* bundle source generator into ZeroAlloc.Scheduling package ([a73225a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a73225a86a006d7dcdd6127b03bc8765d3156f77))
* lock public API surface (PublicApiAnalyzers + api-compat gate) ([#44](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/44)) ([6884723](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/688472316689f793088dcca23c0910e54c963f13))


### Documentation

* update install instructions for bundled generator ([372848a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/372848a477b20055c7e7d1d049d22c174532ee1b))

## [1.0.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.0.2...v1.0.3) (2026-04-30)


### Bug Fixes

* pack generator DLL under analyzers/dotnet/cs ([178b3d8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/178b3d84f02ac56f4fd052cc718e7ecc141e4060))
* pack generator DLL under analyzers/dotnet/cs ([0d4ab9d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0d4ab9dea415ea84240214e7c24adf8e316deabb))

## [1.0.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.0.1...v1.0.2) (2026-04-29)


### Documentation

* **readme:** standardize 5-badge set ([429e2cf](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/429e2cf6cd72c4a835600381a41482a33652447f))
* **readme:** standardize 5-badge set (NuGet/Build/License/AOT/Sponsors) ([03dc0c3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/03dc0c31ebbab25c738523747101bbfb38955af8))

## [1.0.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v1.0.0...v1.0.1) (2026-04-29)


### CI

* **release-please:** add 'deps' to changelog-sections ([d98c83a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d98c83a70e3b36e98c23454d948d1d149f4a644f))
* **release-please:** add 'deps' to changelog-sections ([b34dab7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b34dab74d26d094d0e930a71f4c5cb25e5bcb294))

## [1.0.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.3.0...v1.0.0) (2026-04-28)


### CI

* **release:** pack and publish Scheduling bridge packages (Resilience, Telemetry) ([30ce85b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/30ce85be80f8a59b8a4ed50d41764b85b2bc7861))
* **release:** publish Scheduling bridge packages to NuGet ([18ebf81](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/18ebf817400adec55adbeae874ea252fab4dbf32))


### Chores

* **release:** promote to 1.0.0 stability milestone ([9057afb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9057afbec485800d21c36fe9c879f9b036c10cbf))
* **release:** promote ZeroAlloc.Scheduling to 1.0.0 ([043fbab](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/043fbab14f2c6131c0cb96bebab269c724523f5a))

## 1.0.0

Stability milestone — public API of `ZeroAlloc.Scheduling` is now considered stable. Bundles PR #33 (CI: publish bridge packages — Resilience and Telemetry — to NuGet). This release marks the transition out of pre-1.0 SemVer.

## [0.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.2.1...v0.3.0) (2026-04-28)


### ⚠ BREAKING CHANGES

* **scheduling:** Redis wire format for job hash keys changes from 36-char hyphenated Guid strings to 26-char ULID base32 strings. Live Redis-backed Scheduling deployments must drain queues before upgrading. No CLR-side API change.

### Features

* **scheduling:** finish JobId migration on entity, dashboard, and Redis ([#20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/20)) ([#32](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/32)) ([cd51165](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cd5116539e318a85d0630527051d6c86a8a87e0a))


### Documentation

* add GitHub Sponsors badge to README ([0c5ae25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0c5ae25499a2c90b8369db691ff6a81aba22c93e))

## [0.2.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.2.0...v0.2.1) (2026-04-26)


### Features

* **scheduling.telemetry:** bridge package wiring [Instrument] proxy on IJobTypeExecutor ([#19](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/19)) ([#29](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/29)) ([bc39c3a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bc39c3a4197c8433d1ddb0da732d70d93f95f954))

## [0.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.5...v0.2.0) (2026-04-25)


### ⚠ BREAKING CHANGES

* **scheduling:** AddScheduling() return type changed from IServiceCollection to ISchedulingBuilder. Use builder.Services where you previously chained on IServiceCollection.

### Features

* **scheduling:** migrate DI registration to ISchedulingBuilder fluent API ([#27](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/27)) ([2c3fc88](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/2c3fc888d7db62ab9ec94b42a0692beb708623a2))

## [0.1.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.4...v0.1.5) (2026-04-25)


### Features

* add ZeroAlloc.Scheduling.Resilience bridge package (Scheduling[#18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/18)) ([#25](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/25)) ([9b4d669](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9b4d669bd90713620bdd9c15d8df156c81b133d0))

## [0.1.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.3...v0.1.4) (2026-04-24)


### Features

* **scheduling:** use ConcurrentHeapSpanDictionary for InMemoryJobStore ([#21](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/21)) ([d1ed6f1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d1ed6f1bbf8d7383727aad36f289c1203dc9a2d6))
* telemetry spans, typed JobId, FSM, Outbox bridge + NuGet isolation ([6a2feca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6a2feca3166d6e2eab8ad1dbd49b5e1aa6c5b9f1))
* telemetry, typed JobId, JobStatusFsm, Outbox bridge + NuGet isolation ([5c49338](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/5c493380ffb1c3a20925f4fdc7b9a12c675b1ca0))


### Bug Fixes

* update dashboard and benchmarks to typed JobId ([ccd436c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/ccd436c97c1bdd4edb6f6a27eb6c2c8466d6b7bb))
* update ZeroAlloc.Outbox to 1.2.0 (contains OutboxMessageId) ([72e9129](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/72e91290069ae70e6b7264dd71e321d37c283b22))
* update ZeroAlloc.Outbox to 1.2.1 (OutboxMessageId in public API) ([016ad53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/016ad531aafa8a8266f0e83b1c4e3ddfe87c78f3))
* use JobId.New() in AotSmoke sample (JobContext.JobId is typed JobId) ([eac90df](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/eac90df16583c437751c19b60d952e4d9d4c6d75))

## [0.1.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.2...v0.1.3) (2026-04-24)


### Bug Fixes

* **dashboard:** also fix desktop Delete clipping and 4+1 card reflow ([#13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/13)) ([9a41aab](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9a41aabb3c6b1fa730b2452973ef116a8c3d594c))
* **dashboard:** fit jobs table at tablet viewports; hide ID column &lt; 900px ([#11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/11)) ([126b274](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/126b2744a5045cf14b2fe72f3a2c1011b7015c45))

## [0.1.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.1...v0.1.2) (2026-04-23)


### Performance

* add BenchmarkDotNet project measuring IJob.ExecuteAsync overhead ([#8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/8)) ([366409d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/366409dd0444735b1321f57a64b017f6f9766a4c))


### Documentation

* reference new JobExecute benchmark project ([#9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/9)) ([07ff167](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/07ff167ae7f88ad8665d979535fb93642523d6f3))


### CI

* add AOT publish smoke test (item 1 of [#5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/5)) ([#6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/6)) ([de3c5f0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/de3c5f04fd0d3021a8a71d909746343123d085c9))

## [0.1.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/compare/v0.1.0...v0.1.1) (2026-04-22)


### Features

* **blazor:** add JobsDashboard Blazor component and JobsDashboardClient ([b1ccae3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b1ccae35691d86153a7bbd8c486a3f9a525df4b5))
* **core:** add core contracts — IJob, IJobStore, IScheduler, JobEntry, JobAttribute ([fad239e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/fad239e30951ec67269b5ab37901b872c6566f4f))
* **core:** add DefaultJobSerializer using System.Text.Json ([12b009a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/12b009aa9abd8c17378965a709f2435317b81e21))
* **core:** add DefaultScheduler, SchedulingWorkerService, and DI extensions ([a32a41a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a32a41a44bbbc814f45c058441ae1461fb3bcecc))
* **dashboard:** add Minimal API, embedded HTML/JS UI, IJobDashboardStore ([bdbc88a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bdbc88aa7ed8df080d651287fc681a7a84344466))
* **efcore,redis:** implement IJobDashboardStore on EfCoreJobStore and RedisJobStore ([71e08e9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/71e08e989e7dcf54ab9cfe89dae1bf881a5f5bf6))
* **efcore:** add EfCoreJobStore and SchedulingDbContext ([1552969](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1552969555a6756ccc98dd91da80a0e8bf6c4831))
* **generator:** auto-detect IRequest&lt;Unit&gt; and emit MediatorJobTypeExecutor registration ([3e439a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/3e439a291fb512ecd7e11f4d0855eb3009ee7716))
* **generator:** emit IJobTypeExecutor, DI extension, recurring startup hosted service ([b62e94b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b62e94b0acffeacd6459dea52d5fffb75dd1a51e))
* **inmemory:** add InMemoryJobStore ([f868224](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f868224ae9405fa1652245acb957251b9b946f5f))
* **mediator:** add MediatorJobTypeExecutor and bridge extension ([d2cdc1b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d2cdc1bd2c83bd04f373921abbc6e8da2f59ec50))
* **redis:** add RedisJobStore ([4c38eaa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4c38eaa8af11de71c8656ddefe98b3f5565b01ac))


### Bug Fixes

* **blazor:** fix BaseAddress, HTTP error handling, and code quality issues ([9edde82](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9edde82f18036a3dc4455221d9b486a47598ef18))
* **ci:** add --skip-duplicate and dotnet tool restore to release.yml ([1bf4695](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/1bf46956914baf95b18df029f6e94a512f785ef1))
* **core:** eliminate IServiceScope leak in SchedulingWorkerService ([945ac24](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/945ac244d01bae457bdc1d72c6eca9c45c11c689))
* **core:** IOptionsMonitor hot-reload, per-job MaxAttempts, executor cache, UpsertRecurring consistency ([7561c2d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7561c2d764aa49399b1c91ae1ba133e3ae26b511))
* **dashboard:** UI polish — Dead Letter label, empty state, mobile responsive, max-width container ([a34edfc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a34edfc305c81d3f9e8f3a3d06f5d88742affbe9))
* **efcore:** atomic FetchPendingAsync via ExecuteUpdateAsync conditional claim ([105e877](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/105e87746ba27021ddf2233e7b3f20757f90a215))
* **efcore:** UpsertRecurring guards Running status; FetchPending uses ToJobEntry ([7bd0fcc](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/7bd0fcc95bad2f9f53a2e743565a7cf4e682c208))
* **mediator:** remove incorrect AOT annotations from MediatorJobTypeExecutor ([36924b6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/36924b613808964b14dbe6f2dad563fbcf77a8dc))
* **packaging:** publish Z logo icon to NuGet ([#2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/2)) ([24e2d8c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/24e2d8c27a69bf8e4ab169cd5a87e48fbc9e8c04))


### Documentation

* add dashboard.md ([0138840](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0138840be244aa5278c342b841259a65d7f48187))
* add diagnostics.md (ZASCH001 reference) ([232ccc4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/232ccc44400ac775f619027de9b85779838232e5))
* add docs/CI parity implementation plan ([366927b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/366927b9b7b09a5e6fd7f242851c15e15a472bec))
* add docs/index.md ([b4e7e77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b4e7e77ca1630c663246965ba9f746c927c02e49))
* add getting-started.md ([0724195](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/07241950dd843f01bde05ab05103364113cf3077))
* add mediator-bridge.md ([4be2739](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/4be27397165c947b6d94f62ca3e0b0de9d23017b))
* add performance.md ([56908e1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/56908e1f5b54ffd97d7384c5e8250aacefc6798b))
* add README.md ([8908e8a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/8908e8a75eff0af7e7e612b29823570e7172f09b))
* add source-generator.md ([816d401](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/816d4019fe99595a5e17fc11dfa9a0f678d22064))
* add stores.md (InMemory, EF Core, Redis backends) ([c472950](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c4729506dae1cce4750321cc5414087897e612aa))


### Tests

* add EveryToCron, DefaultScheduler, InMemory dashboard, and Dashboard API endpoint tests ([cc8062a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/cc8062ab8f6d5f87f525cdd5cae9632445c0c910))
* **generator:** add negative assertion — fire-and-forget must not emit IHostedService ([9f1a47b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/9f1a47b8ae82240d30d9d1aee7f8738c16791f1d))


### CI

* add GitHub Actions workflows and release infrastructure ([0be6de4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/0be6de49e57723319343565eaf5be829e27d4973))
* align renovate config with ecosystem standard, add PR template ([afaf676](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/afaf676438fe25c0b014612b490a3342974c07ca))
* fix release-please config structure, standardise website trigger event-type ([bd766f8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bd766f8576b479d7db57a81a72bb6b6c24be9d6f))
* **release-please:** add permissions block so token can create PRs ([#3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/issues/3)) ([bc9e3a1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/bc9e3a11930c71172fd56b009f85c7eeb09a315c))
* upgrade release workflow, add GitHub Release artifact upload ([51b1ed4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/51b1ed4d1228c7dd179af60e8b33ce9f03b04cad))
* upgrade release-please.yml to checkout@v6, setup-dotnet@v5, fix PackageVersion ([6b4ef4a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/6b4ef4a943d6094275d4efaf310d7179d76bc1d3))
* upgrade to actions/checkout@v6, setup-dotnet@v5, add workflow_dispatch ([d93305f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/d93305fb6364ab155e45df2d9d91ba09a1179b14))


### Chores

* add CHANGELOG.md placeholder for release-please ([501f88c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/501f88cc211867b8160d1bfd30904ac7f770b1fd))
* add MIT License ([b446fe7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/b446fe774f5a2c9c3b16f32e1784151e1a4ae909))
* add NuGet package icon ([f664616](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/f664616471b11267cc8ae4e79a1b557304a0729c))
* fix code review issues — pin package versions, remove duplicate properties ([a76ac11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/a76ac11af957a248adfd7f0cbfe8a982ef94396a))
* initial project scaffold ([c107b32](https://github.com/ZeroAlloc-Net/ZeroAlloc.Scheduling/commit/c107b328264934922003a2b460d24385d422a93e))

## Changelog
