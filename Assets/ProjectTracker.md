# Project Tracker: Unity Side-Scrolling Runner

**Project Start Date:** [Add Date]  
**Target Completion:** [Add Date]  
**Unity Version:** 6000.0.58f2  
**Platform:** Android

---

## Phase 1: Project Setup & Foundation
**Goal:** Set up the Unity project structure and core systems

### 1.1 Project Initialization
- [✓] Create new Unity 6.0 project with URP template
- [✓] Set up folder structure as per GDD Section 12
- [✓] Configure Android build settings (orientation, target API)
- [✓] Set up version control (Git)
- [✓] Create .gitignore for Unity project

### 1.2 Core Architecture
- [✓] Create `Singleton.cs` base class
- [✓] Create `GameManager.cs` with state machine (MainMenu, GameLoading, GameStarting, GamePlaying, GamePaused, GameOver, GameVictory)
- [✓] Create `EventManager.cs` for game events
- [✓] Test state transitions with debug logs

### 1.3 ScriptableObjects Setup
- [✓] Create `CharacterData.cs` ScriptableObject
- [✓] Create 3 CharacterData assets (Forester, Urban Runner, Mountaineer)
- [✓] Populate character stats (speed, skill type)

**Phase 1 Milestone:** ✓ Project structure ready, core managers functional

---

## Phase 2: Player Character System
**Goal:** Implement player movement, input, and basic mechanics

### 2.1 Player Controller
- [ ] Create `PlayerController.cs` with Jump and Slide functionality
- [ ] Create simple player 3D capsule placeholder
- [ ] Implement run-in-place animation state
- [ ] Set up Rigidbody and Collider
- [ ] Lock player X position (treadmill effect)

### 2.2 Player Input (Android)
- [ ] Create UI Canvas with Jump Button (bottom-right)
- [ ] Create UI Canvas with Slide Button (bottom-left)
- [ ] Wire up button events to PlayerController
- [ ] Test jump and slide mechanics on Android build

### 2.3 Player State & Health
- [ ] Create `PlayerState.cs` with HP, coins, special items tracking
- [ ] Implement HP system (start with 3 HP)
- [ ] Create `PlayerCollision.cs` for collision detection
- [ ] Implement mercy invincibility (1-2 second flash after damage)
- [ ] Add events: OnPlayerHit, OnCoinCollected, OnSkillActivated

### 2.4 Player Respawn System
- [ ] Implement fall detection (CliffTrigger)
- [ ] Create `OutOfBoundsTrigger.cs` for Safety Net at X=-5
- [ ] Implement respawn pause (1-2 seconds)
- [ ] Implement respawn at safe position
- [ ] Test respawn scenarios (fall and pushed out)

**Phase 2 Milestone:** ✓ Player fully controllable with HP and respawn working

---

## Phase 3: Level Generation System
**Goal:** Create procedural level generation with chunks

### 3.1 Level Manager
- [ ] Create `LevelManager.cs` for chunk spawning
- [ ] Implement chunk pool/queue system
- [ ] Set up chunk spawn position (off-screen right)
- [ ] Implement chunk movement toward player (treadmill effect)
- [ ] Implement chunk despawn when off-screen left

### 3.2 Level Chunks
- [ ] Create `LevelChunk.cs` component
- [ ] Design 3-5 basic chunk prefabs with flat ground
- [ ] Test chunk spawning and movement
- [ ] Implement chunk length tracking for distance calculation

### 3.3 Obstacles & Hazards
- [ ] Create `Obstacle.cs` base class
- [ ] Create Type 1 obstacle (Jump Over - low)
- [ ] Create Type 2 obstacle (Slide Under - high)
- [ ] Create `CliffTrigger.cs` for gaps
- [ ] Design 5-8 chunk prefabs with various obstacles
- [ ] Test obstacle collision and damage

**Phase 3 Milestone:** ✓ Level generates continuously with obstacles

---

## Phase 4: Collectibles & Skills
**Goal:** Implement coins, special items, and character skills

### 4.1 Collectibles System
- [ ] Create `Collectible.cs` base class
- [ ] Create Coin collectible (placeholder model)
- [ ] Create Special Item collectible
- [ ] Implement collection detection
- [ ] Add OnCoinCollected and OnSpecialItemCollected events
- [ ] Place collectibles in level chunks

### 4.2 Skill System Framework
- [ ] Create `SkillManager.cs`
- [ ] Implement skill activation trigger (collect 10 items)
- [ ] Implement skill duration timer (10 seconds)
- [ ] Create skill base class/interface

### 4.3 Individual Skills
- [ ] **Magnet Skill:** Auto-pull nearby coins
- [ ] **Shield Skill:** Block one obstacle hit, break on impact
- [ ] **Invulnerable Skill:** Ignore all damage and gaps
- [ ] Add skill VFX placeholders (particles/glow)
- [ ] Test each skill independently

**Phase 4 Milestone:** ✓ All collectibles and skills functional

---

## Phase 5: Scoring & Progression
**Goal:** Implement distance tracking, star ratings, and win/loss conditions

### 5.1 Score Manager
- [ ] Create `ScoreManager.cs`
- [ ] Implement distance tracking based on spawned chunks
- [ ] Set up 3 target distances per stage (1000m, 2000m, 3000m)
- [ ] Implement star rating logic (1/2/3 stars)

### 5.2 Game Session
- [ ] Create `GameSession.cs` for current run data
- [ ] Track coins, distance, stars during gameplay
- [ ] Implement save/load for best scores (PlayerPrefs)

### 5.3 Win/Loss Conditions
- [ ] Implement Game Over when HP = 0
- [ ] Implement Victory when reaching Final Target Distance
- [ ] Stop level generation at Final Target
- [ ] Trigger appropriate GameManager states
- [ ] Test both win and loss scenarios

**Phase 5 Milestone:** ✓ Complete game loop from start to end

---

## Phase 6: User Interface
**Goal:** Create all UI screens and HUD elements

### 6.1 Main Menu
- [ ] Create `MainMenuController.cs`
- [ ] Design character selection screen layout
- [ ] Implement swipeable card system (3 cards)
- [ ] Display character stats (speed, skill) on cards
- [ ] Implement character selection and game start

### 6.2 In-Game HUD
- [ ] Create `HUDController.cs`
- [ ] Implement HP Display (3 hearts/icons)
- [ ] Implement Coin Counter
- [ ] Create Distance Progress Bar with milestone markers
- [ ] Create Skill Meter (progress to activation)
- [ ] Create Skill Active Timer (radial/bar)
- [ ] Wire up all HUD updates to game events

### 6.3 Result Screen
- [ ] Create `ResultPopupController.cs`
- [ ] Design Game Over/Victory popup
- [ ] Display final star rating (1/2/3)
- [ ] Display distance reached (e.g., "1600m / 3000m")
- [ ] Display total coins collected
- [ ] Add Retry and Main Menu buttons
- [ ] Test both Game Over and Victory screens

### 6.4 UI Polish
- [ ] Add UI animations (fade in/out, scale)
- [ ] Implement touch feedback for buttons
- [ ] Test UI on various Android screen sizes

**Phase 6 Milestone:** ✓ Complete UI flow from menu to results

---

## Phase 7: Audio System
**Goal:** Implement background music and sound effects

### 7.1 Audio Manager
- [ ] Create `AudioManager.cs` singleton
- [ ] Set up AudioSource pools for SFX
- [ ] Implement BGM playback system
- [ ] Add volume controls

### 7.2 Sound Effects
- [ ] Add Jump SFX
- [ ] Add Slide SFX
- [ ] Add Hit/Damage SFX
- [ ] Add Fall/Respawn SFX
- [ ] Add Coin Collect SFX
- [ ] Add Skill Activation SFX
- [ ] Add Skill Active Loop SFX

### 7.3 Background Music
- [ ] Add BGM for Forest stage
- [ ] Add BGM for City stage
- [ ] Add BGM for Icy/Mountain stage
- [ ] Implement BGM switching per character/stage

**Phase 7 Milestone:** ✓ Full audio implementation

---

## Phase 8: Visual Effects & Animations
**Goal:** Add polish with VFX and animations

### 8.1 Player Animations
- [ ] Create Animator Controller for player
- [ ] Add Run animation (looping)
- [ ] Add Jump animation
- [ ] Add Slide animation
- [ ] Add Hit reaction animation
- [ ] Set up animation transitions

### 8.2 Visual Effects
- [ ] Create/import player hit VFX (flash red)
- [ ] Create/import respawn VFX
- [ ] Create/import coin collect particle effect
- [ ] Create/import Magnet skill VFX (magnetic field)
- [ ] Create/import Shield skill VFX (bubble/barrier + pop)
- [ ] Create/import Invulnerable VFX (glow + energy bridge)
- [ ] Add Jump/Slide "whoosh" effects

### 8.3 VFX Integration
- [ ] Wire up VFX to game events
- [ ] Test VFX timing and appearance
- [ ] Optimize particle systems for mobile

**Phase 8 Milestone:** ✓ Game looks polished with VFX

---

## Phase 9: Content Creation
**Goal:** Create 3 themed stages with proper assets

### 9.1 Forest Stage (Character 1)
- [ ] Create 3 unique forest scenes or themes
- [ ] Design 10-15 forest-themed level chunks
- [ ] Place obstacles and collectibles
- [ ] Add environmental props
- [ ] Test difficulty curve

### 9.2 City Stage (Character 2)
- [ ] Create 3 unique city scenes or themes
- [ ] Design 10-15 city-themed level chunks
- [ ] Place obstacles and collectibles
- [ ] Add environmental props
- [ ] Test difficulty curve

### 9.3 Icy/Mountain Stage (Character 3)
- [ ] Create 3 unique mountain scenes or themes
- [ ] Design 10-15 ice/mountain-themed level chunks
- [ ] Place obstacles and collectibles
- [ ] Add environmental props
- [ ] Test difficulty curve

### 9.4 3D Models & Art
- [ ] Create/import 3 character models (rigged)
- [ ] Create/import environment assets (3 themes)
- [ ] Create/import obstacle models
- [ ] Create/import coin and special item models
- [ ] Create UI sprites and icons

**Phase 9 Milestone:** ✓ All 3 stages complete and playable

---

## Phase 10: Balancing & Playtesting
**Goal:** Fine-tune gameplay for optimal experience

### 10.1 Character Balancing
- [ ] Test and adjust Forester speed (baseline ~10)
- [ ] Test and adjust Urban Runner speed (fast ~13)
- [ ] Test and adjust Mountaineer speed (slow ~8)
- [ ] Balance skill durations and effectiveness
- [ ] Ensure each character feels distinct

### 10.2 Level Difficulty
- [ ] Adjust obstacle placement density
- [ ] Balance coin distribution
- [ ] Adjust special item spawn rate
- [ ] Test distance targets (1000m, 2000m, 3000m reachable)
- [ ] Create difficulty progression curve

### 10.3 Playtesting
- [ ] Conduct 10+ test runs per character
- [ ] Gather feedback from 3-5 external testers
- [ ] Document pain points and issues
- [ ] Iterate based on feedback

**Phase 10 Milestone:** ✓ Game is balanced and fun

---

## Phase 11: Optimization & Polish
**Goal:** Optimize for Android performance

### 11.1 Performance Optimization
- [ ] Profile game on target Android device
- [ ] Optimize draw calls and batching
- [ ] Implement object pooling for obstacles/collectibles
- [ ] Optimize particle effects
- [ ] Reduce texture memory usage
- [ ] Target 60 FPS on mid-range Android devices

### 11.2 Bug Fixing
- [ ] Fix all critical bugs
- [ ] Fix all major bugs
- [ ] Address minor bugs and polish issues

### 11.3 Final Polish
- [ ] Add screen transitions
- [ ] Polish UI animations
- [ ] Add haptic feedback (vibration) for Android
- [ ] Test on multiple Android devices/resolutions
- [ ] Ensure no memory leaks

**Phase 11 Milestone:** ✓ Game runs smoothly on Android

---

## Phase 12: Build & Submission
**Goal:** Prepare final build for submission

### 12.1 Build Configuration
- [ ] Set up Android build settings (API level, architecture)
- [ ] Configure app icon and splash screen
- [ ] Set version number and bundle identifier
- [ ] Test release build on device

### 12.2 Documentation
- [ ] Create README.md with setup instructions
- [ ] Document any third-party assets used
- [ ] Create build instructions document

### 12.3 Packaging
- [ ] Clean project (remove Library, Temp folders)
- [ ] Create .zip file of project
- [ ] Verify .zip extracts and opens correctly
- [ ] OR: Push to GitHub repository with proper .gitignore

### 12.4 Final Testing
- [ ] Complete full playthrough of all 3 characters
- [ ] Verify all features work in release build
- [ ] Test on at least 2 different Android devices
- [ ] Final QA checklist complete

**Phase 12 Milestone:** ✓ Project ready for submission

---

## Post-Launch (Optional Enhancements)

### Future Features
- [ ] Add more characters
- [ ] Add power-up variety
- [ ] Implement leaderboards
- [ ] Add daily challenges
- [ ] Create additional stages
- [ ] Add cosmetic character skins
- [ ] Implement ad integration
- [ ] Add in-app purchases

---

## Notes & Issues

### Known Issues
- 

### Design Decisions
- 

### Testing Devices
- Device 1: [Name, OS Version]
- Device 2: [Name, OS Version]

---

**Progress Overview:**
- Phase 1: 🟨 In Progress
- Phase 2: ⬜ Not Started
- Phase 3: ⬜ Not Started
- Phase 4: ⬜ Not Started
- Phase 5: ⬜ Not Started
- Phase 6: ⬜ Not Started
- Phase 7: ⬜ Not Started
- Phase 8: ⬜ Not Started
- Phase 9: ⬜ Not Started
- Phase 10: ⬜ Not Started
- Phase 11: ⬜ Not Started
- Phase 12: ⬜ Not Started

**Legend:** ⬜ Not Started | 🟨 In Progress | ✅ Complete

---

*Last Updated: 2025-11-03*