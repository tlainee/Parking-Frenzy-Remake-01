# Flat Cartoon Design Skill

## Description
Applies the Parking Frenzy Remake flat cartoon visual design system to any visual output — UI screens, game scenes, characters, vehicles, environments, icons, and marketing assets. Use this skill whenever generating images, canvas mockups, or any visual content for this project.

## When to Use
- Generating concept art or mockups for the game
- Creating UI/UX designs (menus, HUD, dialogs)
- Designing in-game assets (cars, obstacles, buildings, props)
- Producing weather/environment effects
- Creating marketing materials or social media assets
- Any visual output that needs consistent Parking Frenzy branding

## Design System

### Aesthetic Direction
**Flat Cartoon** inspired by Clash Royale + Parking Frenzy 2.0:
- Bright, saturated colors on muted backgrounds
- Rounded corners (4-12px for small elements, 12-20px for panels)
- Soft shadows, no hard outlines
- Clean geometric shapes with personality
- 2.5D isometric or 45° top-down perspective for scenes
- Playful but not childish

### Color Palette

| Token | Hex | Usage |
|-------|-----|-------|
| Primary Blue | `#4361ee` | Buttons, links, highlights, player car |
| Blue Dark | `#3a0ca3` | Gradients, hover states |
| Accent Yellow | `#ffd43b` | Stars, coins, rewards, parking lines |
| Success Green | `#51cf66` | Level complete, correct, safe |
| Danger Red | `#ff6b6b` | Collisions, errors, danger |
| Orange | `#ff922b` | Traffic cones, warnings, sunset |
| Teal | `#20c997` | Power-ups, special items |
| Asphalt | `#495057` | Road surface |
| Concrete | `#ced4da` | Sidewalks, barriers |
| Grass | `#82c91e` | Vegetation strips |
| Sky Day | `#74c0fc` | Daytime sky |
| Sky Night | `#1a1a2e` | Night sky, dark backgrounds |

### Vehicle Design Rules
- **3 body types**: Sedan (compact), SUV (tall), Truck (long)
- Rounded rectangular body with slight taper
- Windows: lighter blue tint (`#a5d8ff` at 70% opacity)
- Wheels: dark circle (`#343a40`) + gray hub (`#6c757d`)
- Headlights: warm yellow (`#fff9db`), Taillights: soft red (`#ff8787`)
- Subtle highlight stripe on top (white at 12% opacity)
- 8 standard colors: Blue, Red, Green, Yellow, Silver, Black, Orange, Purple

### Obstacle Design Rules
- Traffic cones: orange triangle + white stripes
- Barriers: red/white striped horizontal bar on gray posts
- Bollards: gray cylinder with yellow bands
- Parked cars: random from vehicle palette
- Dumpsters: green box on dark wheels
- All obstacles cast soft directional shadow

### Environment Design Rules
- Buildings: pastel colored rectangles (`#e8edff`, `#ffe8cc`, `#d3f9d8`) with window grids
- Trees: brown trunk + green circle canopy (2 layers, lighter on top)
- Street lamps: gray pole + warm yellow glow circle
- Road: dark gray with white dashed center lines, yellow parking lines
- Sidewalks: light concrete color with crosswalk stripes
- Props: fire hydrant (red), bench (brown), P-sign (blue circle on pole)

### Weather & Time
- **Day/Clear**: bright sky blue, warm sunlight, sharp shadows
- **Day/Rain**: gray sky, blue rain streaks, wet road reflections (rain color overlay 15%)
- **Evening**: purple-to-pink gradient sky, orange sun low, lamp glow circles
- **Night**: dark navy sky, white star dots, crescent moon, headlight cone beams
- **Fog**: semi-transparent white overlay, reduced visibility
- **Snow**: light gray sky, white dots, white road edges

### UI Component Rules
- **Buttons**: 12px radius, gradient fill (light to dark), bold text, 4px hover lift
- **Cards**: 12-16px radius, subtle border, no heavy shadow
- **HUD panels**: dark translucent bg (`rgba(0,0,0,0.7)`), 12px radius, blur backdrop
- **Star rating**: 5-point star SVG, filled=`#ffd43b`+`#f59f00` stroke, empty=`#dee2e6`
- **Progress bars**: 6-8px height, rounded, gradient green→yellow→red
- **Tags/Pills**: 6px radius for sm, 8px for md, semi-transparent backgrounds

### Animation Principles
- Base transition: `0.2s ease-out`
- Scene transitions: `0.4s ease-in-out`
- Star pop-in: bounce overshoot (scale 1.2 → 1.0)
- Wheel rotation: continuous, speed-proportional
- Collision shake: 3-frame camera offset ±4px
- Speed trail: fading white streaks behind car at high speed

### Typography
- **Primary font**: Segoe UI (system), fallback sans-serif
- **Title**: 48px bold, white with blue glow text-shadow
- **HUD value**: 20-22px bold
- **HUD label**: 10-11px uppercase, gray `#aaa`
- **Button text**: 14-18px bold
- **Hint text**: 11px, white at 50% opacity

### Spacing Scale
`4 / 8 / 12 / 16 / 20 / 24 / 32 / 48` pixels

## Output Checklist
When producing any visual for this project, verify:
1. Colors match the palette above (no random colors)
2. All corners are rounded (no sharp 0px unless intentional)
3. Shadows are soft and directional (top-left light source)
4. Vehicles follow the 3 body-type system
5. UI uses dark translucent panels with blur
6. Text hierarchy follows the typography scale
7. Animations use the timing values specified
