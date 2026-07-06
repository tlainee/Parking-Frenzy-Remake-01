#!/usr/bin/env python3
"""Generate 120+ parking levels for Parking Frenzy Godot."""
import json, math, random

random.seed(42)

levels = []

def mk(id, name, tl, st, bonus, sx, sz, sr, spots, obs, weather="clear", tod="day"):
    return {
        "id": id, "name": name, "time_limit": tl,
        "star_thresholds": st, "level_bonus": bonus,
        "spawn": {"x": sx, "z": sz, "rotation": sr},
        "spots": spots, "obstacles": obs,
        "weather": weather, "time_of_day": tod
    }

def spot(x, z, r=0):
    return {"x": x, "z": z, "rotation": r}

def obs(x, z, w, d, t="static_car"):
    return {"x": x, "z": z, "w": w, "d": d, "type": t}

# ============================================================
# STAGE 1: BEGINNER (1-24) — 1 spot, 0-2 obstacles, clear/day
# ============================================================

levels.append(mk(0, "First Park", 90, [80, 160, 280], 10,
    0, -10, 0, [spot(0, 10)], []))

levels.append(mk(1, "Side Cars", 85, [80, 160, 280], 10,
    0, -10, 0, [spot(0, 10)],
    [obs(-4, 10, 2, 4), obs(4, 10, 2, 4)]))

levels.append(mk(2, "Back It Up", 80, [90, 180, 300], 10,
    0, 10, 180, [spot(0, -8, 180)],
    [obs(-4, -8, 2, 4), obs(4, -8, 2, 4)]))

levels.append(mk(3, "Cone Guide", 80, [90, 180, 300], 10,
    0, -12, 0, [spot(0, 8)],
    [obs(-2, 8, 1, 1, "cone"), obs(2, 8, 1, 1, "cone")]))

levels.append(mk(4, "Offset Entry", 80, [90, 180, 300], 11,
    -5, -10, 0, [spot(5, 10)],
    [obs(0, 0, 2, 4), obs(8, 10, 2, 4)]))

levels.append(mk(5, "Wall Stop", 75, [90, 180, 300], 11,
    0, -8, 0, [spot(0, 10)],
    [obs(0, 14, 8, 1, "wall"), obs(-4, 10, 2, 4), obs(4, 10, 2, 4)]))

levels.append(mk(6, "Long Haul", 85, [90, 180, 300], 11,
    0, -18, 0, [spot(0, 15)],
    [obs(-3, 0, 1, 1, "cone"), obs(3, 0, 1, 1, "cone")]))

levels.append(mk(7, "Right Turn", 75, [90, 180, 300], 12,
    -10, 0, 90, [spot(10, 0, 90)],
    [obs(10, -5, 2, 4), obs(10, 5, 2, 4)]))

levels.append(mk(8, "Parallel 101", 80, [100, 200, 320], 12,
    0, -5, 0, [spot(8, 0, 90)],
    [obs(8, -5, 2, 4), obs(8, 5, 2, 4)]))

levels.append(mk(9, "Cone Channel", 75, [100, 200, 320], 12,
    0, -12, 0, [spot(0, 12)],
    [obs(-2, 0, 1, 1, "cone"), obs(2, 0, 1, 1, "cone"),
     obs(-2, 6, 1, 1, "cone"), obs(2, 6, 1, 1, "cone")]))

levels.append(mk(10, "Angled Spot", 75, [100, 200, 320], 12,
    0, -10, 0, [spot(5, 8, 45)],
    [obs(0, 8, 2, 4), obs(10, 8, 2, 4)]))

levels.append(mk(11, "Bollard Dodge", 75, [100, 200, 320], 12,
    0, -10, 0, [spot(0, 12)],
    [obs(0, 2, 1, 1, "bollard"), obs(-4, 12, 2, 4)]))

levels.append(mk(12, "Back Wall", 75, [100, 200, 320], 13,
    0, -8, 0, [spot(0, 10)],
    [obs(0, 14, 6, 1, "wall"), obs(-4, 6, 2, 4), obs(4, 6, 2, 4)]))

levels.append(mk(13, "Zigzag Cones", 70, [100, 200, 320], 13,
    0, -12, 0, [spot(0, 12)],
    [obs(-2, -4, 1, 1, "cone"), obs(2, 0, 1, 1, "cone"),
     obs(-2, 4, 1, 1, "cone"), obs(2, 8, 1, 1, "cone")]))

levels.append(mk(14, "Left Turn", 75, [100, 200, 320], 13,
    10, 0, 270, [spot(-10, 0, 270)],
    [obs(-10, -5, 2, 4), obs(-10, 5, 2, 4)]))

levels.append(mk(15, "Barrier Lane", 70, [100, 200, 320], 13,
    0, -12, 0, [spot(0, 12)],
    [obs(-2, 0, 1, 8, "barrier"), obs(2, 0, 1, 8, "barrier")]))

levels.append(mk(16, "Guided Reverse", 70, [100, 200, 340], 14,
    0, 8, 180, [spot(0, -10, 180)],
    [obs(-3, -10, 1, 1, "cone"), obs(3, -10, 1, 1, "cone"),
     obs(0, -14, 6, 1, "wall")]))

levels.append(mk(17, "Corner Spot", 70, [100, 200, 340], 14,
    -8, -8, 0, [spot(8, 10)],
    [obs(4, 10, 2, 4), obs(12, 10, 2, 4), obs(8, 14, 6, 1, "wall")]))

levels.append(mk(18, "Car Dodge", 70, [100, 200, 340], 14,
    0, -15, 0, [spot(0, 12)],
    [obs(-5, 0, 2, 4), obs(5, 5, 2, 4)]))

levels.append(mk(19, "Angle Wall", 70, [110, 220, 360], 14,
    0, -10, 0, [spot(6, 8, 45)],
    [obs(6, 12, 8, 1, "wall"), obs(0, 8, 2, 4)]))

levels.append(mk(20, "Twin Bollards", 70, [110, 220, 360], 14,
    0, -10, 0, [spot(0, 10)],
    [obs(-2, 10, 1, 1, "bollard"), obs(2, 10, 1, 1, "bollard"),
     obs(0, 14, 6, 1, "wall")]))

levels.append(mk(21, "Curve In", 70, [110, 220, 360], 15,
    -10, -8, 45, [spot(8, 10)],
    [obs(0, 0, 2, 4), obs(4, 5, 1, 1, "cone"), obs(-4, 5, 2, 4)]))

levels.append(mk(22, "Parallel Cones", 70, [110, 220, 360], 15,
    0, -5, 0, [spot(8, 0, 90)],
    [obs(8, -5, 2, 4), obs(8, 5, 2, 4),
     obs(4, -2, 1, 1, "cone"), obs(4, 2, 1, 1, "cone")]))

levels.append(mk(23, "Graduation", 65, [120, 240, 380], 15,
    0, -12, 0, [spot(0, 12, 180)],
    [obs(-4, 12, 2, 4), obs(4, 12, 2, 4),
     obs(-2, 4, 1, 1, "cone"), obs(2, 4, 1, 1, "cone"),
     obs(0, 16, 8, 1, "wall")]))

# ============================================================
# STAGE 2: INTERMEDIATE (25-48) — 1-2 spots, 2-5 obs
# ============================================================

levels.append(mk(24, "Dual Choice", 70, [120, 240, 380], 15,
    0, -12, 0, [spot(-6, 10), spot(6, 10)],
    [obs(0, 10, 2, 4), obs(-6, 14, 6, 1, "wall"), obs(6, 14, 6, 1, "wall")]))

levels.append(mk(25, "L-Turn", 65, [120, 240, 400], 16,
    -10, -10, 0, [spot(10, 10, 90)],
    [obs(0, 0, 1, 10, "barrier"), obs(10, 0, 10, 1, "barrier"),
     obs(10, -5, 2, 4)]))

levels.append(mk(26, "S-Bend", 65, [120, 240, 400], 16,
    -5, -15, 0, [spot(5, 15)],
    [obs(-3, -5, 1, 6, "barrier"), obs(3, 0, 1, 6, "barrier"),
     obs(-3, 5, 1, 6, "barrier"), obs(3, 10, 1, 6, "barrier")]))

levels.append(mk(27, "Cone Slalom", 65, [130, 260, 420], 16,
    0, -15, 0, [spot(0, 15)],
    [obs(-3, -8, 1, 1, "cone"), obs(3, -3, 1, 1, "cone"),
     obs(-3, 2, 1, 1, "cone"), obs(3, 7, 1, 1, "cone"),
     obs(0, 12, 1, 1, "cone")]))

levels.append(mk(28, "Side Street", 65, [130, 260, 420], 17,
    0, -10, 0, [spot(10, 5, 90)],
    [obs(10, 0, 2, 4), obs(10, 10, 2, 4),
     obs(5, 5, 1, 1, "cone"), obs(0, 0, 2, 4)]))

levels.append(mk(29, "Tight Parallel", 60, [130, 260, 420], 17,
    0, -5, 0, [spot(8, 0, 90)],
    [obs(8, -5, 2, 4), obs(8, 5, 2, 4),
     obs(4, 0, 1, 1, "bollard"), obs(12, 0, 1, 6, "wall")]))

levels.append(mk(30, "Double Park", 65, [130, 260, 420], 17,
    0, -12, 0, [spot(-5, 10), spot(5, 10)],
    [obs(0, 5, 2, 4), obs(-5, 14, 8, 1, "wall"), obs(5, 14, 8, 1, "wall")]))

levels.append(mk(31, "Barrier Maze", 60, [130, 260, 440], 18,
    0, -15, 0, [spot(0, 15)],
    [obs(-4, -8, 1, 8, "barrier"), obs(4, -4, 1, 8, "barrier"),
     obs(-4, 4, 1, 8, "barrier"), obs(4, 8, 1, 8, "barrier")]))

levels.append(mk(32, "Angled Double", 60, [130, 260, 440], 18,
    0, -10, 0, [spot(-5, 8, 45), spot(5, 8, 315)],
    [obs(0, 12, 8, 1, "wall"), obs(-10, 8, 2, 4)]))

levels.append(mk(33, "Reverse Channel", 60, [140, 280, 440], 18,
    0, 12, 180, [spot(0, -10, 180)],
    [obs(-2, 0, 1, 8, "barrier"), obs(2, 0, 1, 8, "barrier"),
     obs(0, -14, 6, 1, "wall")]))

levels.append(mk(34, "Foggy Morning", 65, [140, 280, 440], 18,
    0, -12, 0, [spot(0, 12)],
    [obs(-3, 0, 2, 4), obs(3, 5, 2, 4), obs(-3, 10, 1, 1, "cone")],
    "fog"))

levels.append(mk(35, "Misty Path", 60, [140, 280, 460], 19,
    -8, -10, 0, [spot(8, 10, 45)],
    [obs(0, 0, 2, 4), obs(8, 14, 8, 1, "wall"), obs(4, 8, 1, 1, "bollard")],
    "fog"))

levels.append(mk(36, "Fog Parallel", 60, [140, 280, 460], 19,
    0, -5, 0, [spot(10, 0, 90)],
    [obs(10, -5, 2, 4), obs(10, 5, 2, 4),
     obs(6, -3, 1, 1, "cone"), obs(6, 3, 1, 1, "cone")],
    "fog"))

levels.append(mk(37, "Hazy Cones", 60, [140, 280, 460], 19,
    0, -15, 0, [spot(0, 15)],
    [obs(-2, -6, 1, 1, "cone"), obs(2, -1, 1, 1, "cone"),
     obs(-2, 4, 1, 1, "cone"), obs(2, 9, 1, 1, "cone")],
    "fog"))

levels.append(mk(38, "Twin Spots Fog", 60, [150, 300, 480], 20,
    0, -12, 0, [spot(-6, 10), spot(6, 10)],
    [obs(0, 4, 2, 4), obs(-6, 14, 6, 1, "wall"),
     obs(6, 14, 6, 1, "wall"), obs(0, 10, 1, 1, "cone")],
    "fog"))

levels.append(mk(39, "Wall Corridor", 55, [150, 300, 480], 20,
    0, -15, 0, [spot(0, 15)],
    [obs(-3, -5, 1, 12, "wall"), obs(3, -5, 1, 12, "wall"),
     obs(-3, 10, 1, 8, "wall"), obs(3, 10, 1, 8, "wall")],
    "fog"))

levels.append(mk(40, "Angled Fog", 60, [150, 300, 480], 20,
    0, -10, 0, [spot(6, 8, 45)],
    [obs(0, 0, 2, 4), obs(6, 12, 8, 1, "wall"),
     obs(-4, 8, 1, 1, "cone"), obs(12, 8, 2, 4)],
    "fog"))

levels.append(mk(41, "Barrier Fog", 55, [150, 300, 500], 21,
    0, -12, 0, [spot(0, 12, 180)],
    [obs(-3, 0, 1, 6, "barrier"), obs(3, 4, 1, 6, "barrier"),
     obs(-3, 8, 1, 6, "barrier"), obs(0, 16, 8, 1, "wall")],
    "fog"))

levels.append(mk(42, "Foggy Reverse", 55, [150, 300, 500], 21,
    0, 10, 180, [spot(0, -10, 180)],
    [obs(-3, -10, 2, 4), obs(3, -10, 2, 4),
     obs(0, -14, 8, 1, "wall"), obs(0, 0, 1, 1, "bollard")],
    "clear"))

levels.append(mk(43, "Multi Cone", 55, [160, 320, 500], 21,
    0, -15, 0, [spot(0, 12)],
    [obs(-2, -6, 1, 1, "cone"), obs(2, -2, 1, 1, "cone"),
     obs(-2, 2, 1, 1, "cone"), obs(2, 6, 1, 1, "cone"),
     obs(0, 10, 1, 1, "cone")],
    "clear"))

levels.append(mk(44, "L-Shape", 55, [160, 320, 500], 22,
    -10, -10, 0, [spot(10, 12, 90)],
    [obs(0, -5, 1, 10, "wall"), obs(5, 5, 10, 1, "wall"),
     obs(10, 0, 2, 4), obs(14, 12, 1, 6, "wall")],
    "fog"))

levels.append(mk(45, "Bollard Row", 55, [160, 320, 520], 22,
    0, -12, 0, [spot(0, 12)],
    [obs(-2, -4, 1, 1, "bollard"), obs(2, 0, 1, 1, "bollard"),
     obs(-2, 4, 1, 1, "bollard"), obs(2, 8, 1, 1, "bollard"),
     obs(0, 16, 6, 1, "wall")],
    "clear"))

levels.append(mk(46, "Tight Angled", 55, [160, 320, 520], 22,
    0, -10, 0, [spot(-6, 8, 45), spot(6, 8, 315)],
    [obs(0, 4, 2, 4), obs(-6, 12, 8, 1, "wall"),
     obs(6, 12, 8, 1, "wall"), obs(0, 8, 1, 1, "cone")],
    "fog"))

levels.append(mk(47, "Stage Clear", 55, [170, 340, 540], 25,
    0, -15, 0, [spot(-5, 12), spot(5, 12)],
    [obs(0, 0, 2, 4), obs(-5, 16, 8, 1, "wall"),
     obs(5, 16, 8, 1, "wall"), obs(-8, 5, 1, 1, "cone"),
     obs(8, 5, 1, 1, "cone")],
    "fog"))

# ============================================================
# STAGE 3: ADVANCED (49-72) — 2-3 spots, 4-8 obs
# ============================================================

s3 = [
    # id, name, spots_data, obstacles, spawn
    (48, "Triple Threat",
     [spot(-6,10), spot(0,10), spot(6,10)],
     [obs(-10,10,2,4), obs(10,10,2,4), obs(0,14,14,1,"wall"),
      obs(-3,5,1,1,"cone"), obs(3,5,1,1,"cone")],
     0,-12,0, "clear","day"),
    (49, "Dense Lot",
     [spot(-5,10), spot(5,10)],
     [obs(-10,5,2,4), obs(10,5,2,4), obs(0,5,2,4),
      obs(-5,14,8,1,"wall"), obs(5,14,8,1,"wall"), obs(0,-2,1,1,"cone")],
     0,-12,0, "clear","day"),
    (50, "Rain Debut",
     [spot(-8,12), spot(0,12), spot(8,12)],
     [obs(-4,6,2,4), obs(4,6,2,4), obs(0,16,18,1,"wall"),
      obs(-8,0,1,1,"cone"), obs(8,0,1,1,"cone"), obs(0,0,2,4)],
     0,-15,0, "rain","day"),
    (51, "Wet Cones",
     [spot(-5,10,45), spot(5,10,315)],
     [obs(-2,-2,1,1,"cone"), obs(2,2,1,1,"cone"), obs(-2,6,1,1,"cone"),
      obs(2,10,1,1,"cone"), obs(0,14,10,1,"wall")],
     0,-12,0, "rain","day"),
    (52, "Slippery Path",
     [spot(-6,12), spot(6,12)],
     [obs(-3,0,1,8,"barrier"), obs(3,4,1,8,"barrier"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"), obs(0,8,2,4)],
     0,-15,0, "rain","day"),
    (53, "Evening Lot",
     [spot(-6,10,90), spot(0,10,90), spot(6,10,90)],
     [obs(-10,10,2,4), obs(10,10,2,4), obs(-6,14,1,6,"wall"),
      obs(0,14,1,6,"wall"), obs(6,14,1,6,"wall"), obs(0,5,2,4)],
     0,-12,0, "rain","day"),
    (54, "Dusk Park",
     [spot(-5,12,180), spot(5,12,180)],
     [obs(-5,8,2,4), obs(5,8,2,4), obs(0,8,2,4),
      obs(-5,16,8,1,"wall"), obs(5,16,8,1,"wall"), obs(0,2,1,1,"bollard")],
     0,-10,0, "rain","evening"),
    (55, "Triple Reverse",
     [spot(-6,-10,180), spot(0,-10,180), spot(6,-10,180)],
     [obs(-10,-10,2,4), obs(10,-10,2,4), obs(-6,-14,14,1,"wall"),
      obs(0,-14,14,1,"wall"), obs(6,-14,14,1,"wall"),
      obs(-3,-4,1,1,"cone"), obs(3,-4,1,1,"cone")],
     0,12,180, "rain","evening"),
    (56, "Rainy Maze",
     [spot(-8,12), spot(8,12)],
     [obs(-4,-4,1,8,"barrier"), obs(4,0,1,8,"barrier"),
      obs(-4,4,1,8,"barrier"), obs(4,8,1,8,"barrier"),
      obs(-8,16,8,1,"wall"), obs(8,16,8,1,"wall"), obs(0,6,2,4)],
     0,-15,0, "rain","evening"),
    (57, "Wet Barriers",
     [spot(-5,10,45), spot(5,10,315)],
     [obs(-2,-2,1,6,"barrier"), obs(2,2,1,6,"barrier"),
      obs(-5,14,8,1,"wall"), obs(5,14,8,1,"wall"),
      obs(0,6,1,1,"cone"), obs(0,-6,2,4)],
     0,-15,0, "rain","evening"),
    (58, "Night Approach",
     [spot(-6,12), spot(6,12)],
     [obs(0,0,2,4), obs(-6,6,2,4), obs(6,6,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,3,1,1,"bollard"), obs(3,3,1,1,"bollard")],
     0,-12,0, "rain","evening"),
    (59, "Multi Angle",
     [spot(-6,10,45), spot(0,10), spot(6,10,315)],
     [obs(-10,10,2,4), obs(10,10,2,4), obs(0,14,16,1,"wall"),
      obs(-3,4,1,1,"cone"), obs(3,4,1,1,"cone"), obs(0,-2,2,4)],
     0,-15,0, "rain","evening"),
    (60, "Rainy Parallel",
     [spot(-8,0,90), spot(8,0,90)],
     [obs(-8,-6,2,4), obs(-8,6,2,4), obs(8,-6,2,4), obs(8,6,2,4),
      obs(0,-3,1,1,"cone"), obs(0,3,1,1,"cone"), obs(-4,0,2,4)],
     0,-12,0, "rain","evening"),
    (61, "Cone Forest",
     [spot(-5,12), spot(5,12)],
     [obs(-3,-6,1,1,"cone"), obs(3,-3,1,1,"cone"), obs(-3,0,1,1,"cone"),
      obs(3,3,1,1,"cone"), obs(-3,6,1,1,"cone"), obs(3,9,1,1,"cone"),
      obs(0,16,12,1,"wall")],
     0,-15,0, "fog","evening"),
    (62, "Evening Fog",
     [spot(-6,10), spot(0,10)],
     [obs(-3,0,2,4), obs(3,4,2,4), obs(-6,14,8,1,"wall"),
      obs(0,14,8,1,"wall"), obs(6,5,1,1,"cone")],
     0,-12,0, "fog","evening"),
    (63, "Triple Choice",
     [spot(-8,12), spot(0,12), spot(8,12)],
     [obs(-4,6,2,4), obs(4,6,2,4), obs(-8,16,8,1,"wall"),
      obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(0,0,1,1,"bollard"), obs(-4,-4,1,1,"cone")],
     0,-15,0, "fog","evening"),
    (64, "Wet Bollards",
     [spot(-5,10), spot(5,10)],
     [obs(-2,-4,1,1,"bollard"), obs(2,0,1,1,"bollard"),
      obs(-2,4,1,1,"bollard"), obs(2,8,1,1,"bollard"),
      obs(-5,14,8,1,"wall"), obs(5,14,8,1,"wall"), obs(0,6,2,4)],
     0,-15,0, "rain","day"),
    (65, "Dense Fog",
     [spot(-6,10,45), spot(6,10,315)],
     [obs(-3,-2,2,4), obs(3,2,2,4), obs(0,6,2,4),
      obs(-6,14,8,1,"wall"), obs(6,14,8,1,"wall"),
      obs(-3,8,1,1,"cone"), obs(3,8,1,1,"cone")],
     0,-12,0, "fog","day"),
    (66, "Maze Runner",
     [spot(-8,12), spot(8,12)],
     [obs(-4,-6,1,10,"wall"), obs(4,-2,1,10,"wall"),
      obs(-4,4,1,10,"wall"), obs(4,8,1,10,"wall"),
      obs(-8,16,8,1,"wall"), obs(8,16,8,1,"wall")],
     0,-18,0, "rain","evening"),
    (67, "Angled Trio",
     [spot(-6,10,45), spot(0,10,45), spot(6,10,45)],
     [obs(-10,10,2,4), obs(10,10,2,4), obs(0,14,16,1,"wall"),
      obs(-3,4,1,1,"cone"), obs(3,4,1,1,"cone"), obs(0,0,2,4)],
     0,-15,0, "rain","evening"),
    (68, "Stormy Lot",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-10,6,2,4), obs(10,6,2,4), obs(0,6,2,4),
      obs(-6,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,0,1,1,"cone"), obs(3,0,1,1,"cone")],
     0,-15,0, "rain","evening"),
    (69, "Barrier Grid",
     [spot(-5,12,90), spot(5,12,270)],
     [obs(-2,-4,1,6,"barrier"), obs(2,0,1,6,"barrier"),
      obs(-2,4,1,6,"barrier"), obs(2,8,1,6,"barrier"),
      obs(-5,16,8,1,"wall"), obs(5,16,8,1,"wall"), obs(0,6,2,4)],
     0,-15,0, "fog","day"),
    (70, "Rain Reverse",
     [spot(-6,-10,180), spot(0,-10,180), spot(6,-10,180)],
     [obs(-10,-6,2,4), obs(10,-6,2,4), obs(0,-6,2,4),
      obs(-6,-14,14,1,"wall"), obs(6,-14,14,1,"wall"),
      obs(-3,0,1,1,"cone"), obs(3,0,1,1,"cone")],
     0,15,180, "rain","evening"),
    (71, "Advanced Final",
     [spot(-8,12), spot(0,12,90), spot(8,12)],
     [obs(-4,6,2,4), obs(4,6,2,4), obs(-8,16,8,1,"wall"),
      obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-4,-2,1,1,"cone"), obs(4,-2,1,1,"cone"), obs(0,2,2,4)],
     0,-18,0, "rain","evening"),
]

for (lid, name, spots, obstacles, spx, spz, spr, w, tod) in s3:
    tl = max(45, 65 - (lid - 48))
    bonus = 25 + (lid - 48)
    st = [120 + (lid-48)*5, 240 + (lid-48)*10, 400 + (lid-48)*15]
    levels.append(mk(lid, name, tl, st, bonus, spx, spz, spr, spots, obstacles, w, tod))

# ============================================================
# STAGE 4: EXPERT (72-95) — 2-4 spots, 6-12 obs
# ============================================================

s4 = [
    (72, "Expert Start",
     [spot(-8,12), spot(-3,12), spot(3,12), spot(8,12)],
     [obs(-12,6,2,4), obs(12,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone")],
     0,-15,0, "snow","day"),
    (73, "Four Corners",
     [spot(-10,10), spot(-4,10), spot(4,10), spot(10,10)],
     [obs(-7,5,2,4), obs(7,5,2,4), obs(0,5,2,4),
      obs(-10,14,8,1,"wall"), obs(-2,14,8,1,"wall"),
      obs(6,14,8,1,"wall"), obs(14,14,1,8,"wall"),
      obs(-3,-2,1,1,"cone"), obs(3,-2,1,1,"cone")],
     0,-15,0, "snow","day"),
    (74, "Snow Debut",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-10,6,2,4), obs(10,6,2,4), obs(0,6,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,0,1,1,"cone"), obs(3,0,1,1,"cone"), obs(0,-5,2,4)],
     0,-18,0, "snow","day"),
    (75, "Frozen Lot",
     [spot(-8,10,45), spot(0,10), spot(8,10,315)],
     [obs(-4,4,2,4), obs(4,4,2,4), obs(-8,14,8,1,"wall"),
      obs(0,14,8,1,"wall"), obs(8,14,8,1,"wall"),
      obs(-2,-4,1,1,"cone"), obs(2,-4,1,1,"cone"), obs(0,0,2,4)],
     0,-15,0, "snow","day"),
    (76, "Icy Cones",
     [spot(-5,12), spot(5,12)],
     [obs(-3,-8,1,1,"cone"), obs(3,-4,1,1,"cone"), obs(-3,0,1,1,"cone"),
      obs(3,4,1,1,"cone"), obs(-3,8,1,1,"cone"), obs(3,12,1,1,"cone"),
      obs(-5,16,8,1,"wall"), obs(5,16,8,1,"wall")],
     0,-18,0, "snow","day"),
    (77, "Night Expert",
     [spot(-6,12), spot(6,12)],
     [obs(-3,0,2,4), obs(3,4,2,4), obs(0,8,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,6,1,1,"bollard"), obs(3,6,1,1,"bollard"), obs(0,-4,1,1,"cone")],
     0,-15,0, "snow","night"),
    (78, "Dark Maze",
     [spot(-8,12), spot(8,12)],
     [obs(-4,-6,1,10,"wall"), obs(4,-2,1,10,"wall"),
      obs(-4,4,1,10,"wall"), obs(4,8,1,10,"wall"),
      obs(-8,16,8,1,"wall"), obs(8,16,8,1,"wall"), obs(0,2,2,4)],
     0,-18,0, "snow","night"),
    (79, "Snow Barriers",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-3,-4,1,8,"barrier"), obs(3,0,1,8,"barrier"),
      obs(-3,4,1,8,"barrier"), obs(3,8,1,8,"barrier"),
      obs(-6,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(6,16,8,1,"wall")],
     0,-18,0, "snow","day"),
    (80, "Frozen Bollards",
     [spot(-6,12), spot(6,12)],
     [obs(-3,-6,1,1,"bollard"), obs(3,-2,1,1,"bollard"),
      obs(-3,2,1,1,"bollard"), obs(3,6,1,1,"bollard"),
      obs(-3,10,1,1,"bollard"), obs(0,16,12,1,"wall"),
      obs(-6,6,2,4), obs(6,6,2,4)],
     0,-15,0, "snow","day"),
    (81, "Quad Spots",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-4,-2,1,1,"cone"), obs(4,-2,1,1,"cone")],
     0,-18,0, "snow","day"),
    (82, "Snowy Maze",
     [spot(-8,12), spot(0,12), spot(8,12)],
     [obs(-4,-6,1,8,"barrier"), obs(4,-2,1,8,"barrier"),
      obs(-4,2,1,8,"barrier"), obs(4,6,1,8,"barrier"),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"),
      obs(8,16,8,1,"wall"), obs(0,0,2,4)],
     0,-18,0, "snow","day"),
    (83, "Ice Corridor",
     [spot(-5,12), spot(5,12)],
     [obs(-2,-8,1,12,"wall"), obs(2,-8,1,12,"wall"),
      obs(-2,8,1,12,"wall"), obs(2,8,1,12,"wall"),
      obs(0,16,10,1,"wall"), obs(-5,6,2,4), obs(5,6,2,4)],
     0,-18,0, "snow","day"),
    (84, "Night Parallel",
     [spot(-8,0,90), spot(8,0,90)],
     [obs(-8,-6,2,4), obs(-8,6,2,4), obs(8,-6,2,4), obs(8,6,2,4),
      obs(-4,0,2,4), obs(4,0,2,4),
      obs(-8,10,1,6,"wall"), obs(8,10,1,6,"wall")],
     0,-15,0, "snow","night"),
    (85, "Blizzard Start",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-10,6,2,4), obs(10,6,2,4), obs(0,6,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,-2,1,1,"cone"), obs(3,-2,1,1,"cone"),
      obs(0,2,1,1,"bollard"), obs(-3,-8,2,4)],
     0,-18,0, "snow","day"),
    (86, "Frosty Angles",
     [spot(-8,10,45), spot(-3,10,45), spot(3,10,315), spot(8,10,315)],
     [obs(-12,10,2,4), obs(12,10,2,4),
      obs(-8,14,8,1,"wall"), obs(0,14,8,1,"wall"), obs(8,14,8,1,"wall"),
      obs(-5,0,1,1,"cone"), obs(5,0,1,1,"cone"), obs(0,4,2,4)],
     0,-15,0, "snow","day"),
    (87, "Deep Snow",
     [spot(-8,12), spot(0,12,90), spot(8,12)],
     [obs(-4,-4,2,4), obs(4,0,2,4), obs(-4,4,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,8,1,1,"bollard"), obs(2,8,1,1,"bollard")],
     0,-18,0, "snow","day"),
    (88, "Midnight Park",
     [spot(-6,12), spot(6,12)],
     [obs(-3,0,2,4), obs(3,4,2,4), obs(-3,8,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(0,6,1,1,"bollard"), obs(-3,-4,1,1,"cone"), obs(3,-4,1,1,"cone")],
     0,-15,0, "snow","night"),
    (89, "Snow Storm",
     [spot(-8,12), spot(-3,12), spot(3,12), spot(8,12)],
     [obs(-5,6,2,4), obs(5,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone"), obs(0,-6,1,1,"bollard")],
     0,-18,0, "snow","day"),
    (90, "Frozen Grid",
     [spot(-8,12,90), spot(0,12,90), spot(8,12,90)],
     [obs(-4,-4,1,8,"barrier"), obs(4,0,1,8,"barrier"),
      obs(-4,4,1,8,"barrier"), obs(4,8,1,8,"barrier"),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(0,4,2,4)],
     0,-18,0, "snow","day"),
    (91, "Ice Maze",
     [spot(-6,12), spot(6,12)],
     [obs(-3,-8,1,10,"wall"), obs(3,-4,1,10,"wall"),
      obs(-3,0,1,10,"wall"), obs(3,4,1,10,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,8,1,1,"bollard"), obs(3,8,1,1,"bollard")],
     0,-18,0, "snow","day"),
    (92, "Arctic Winds",
     [spot(-8,10), spot(-3,10), spot(3,10), spot(8,10)],
     [obs(-12,5,2,4), obs(12,5,2,4), obs(-5,5,2,4), obs(5,5,2,4),
      obs(-8,14,8,1,"wall"), obs(0,14,8,1,"wall"), obs(8,14,8,1,"wall"),
      obs(-4,-4,1,1,"cone"), obs(4,-4,1,1,"cone"), obs(0,0,1,1,"bollard")],
     0,-18,0, "snow","day"),
    (93, "Polar Night",
     [spot(-6,12,45), spot(0,12), spot(6,12,315)],
     [obs(-10,6,2,4), obs(10,6,2,4), obs(0,6,2,4),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard"),
      obs(-3,-6,1,1,"cone"), obs(3,-6,1,1,"cone")],
     0,-18,0, "snow","night"),
    (94, "Whiteout",
     [spot(-8,12), spot(0,12), spot(8,12)],
     [obs(-4,-4,2,4), obs(4,0,2,4), obs(-4,4,2,4), obs(4,8,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,-8,1,1,"cone"), obs(2,-8,1,1,"cone")],
     0,-18,0, "snow","day"),
    (95, "Expert Final",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone"),
      obs(0,2,1,1,"bollard"), obs(0,-6,2,4)],
     0,-18,0, "snow","day"),
]

for (lid, name, spots, obstacles, spx, spz, spr, w, tod) in s4:
    tl = max(40, 60 - (lid - 72))
    bonus = 40 + (lid - 72)
    st = [150 + (lid-72)*5, 300 + (lid-72)*10, 500 + (lid-72)*15]
    levels.append(mk(lid, name, tl, st, bonus, spx, spz, spr, spots, obstacles, w, tod))

# ============================================================
# STAGE 5: EXTREME (96-120) — 3-4 spots, 8-15 obs
# ============================================================

s5 = [
    (96, "Extreme Start",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone"),
      obs(0,2,1,1,"bollard"), obs(-4,-6,2,4)],
     0,-18,0, "snow","night"),
    (97, "Narrow Gap",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-2,-8,1,14,"wall"), obs(2,-8,1,14,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,0,2,4), obs(4,4,2,4),
      obs(-1,6,1,1,"bollard"), obs(1,6,1,1,"bollard"), obs(0,-4,1,1,"cone")],
     0,-18,0, "rain","night"),
    (98, "Precision Park",
     [spot(-8,12,45), spot(-3,12), spot(3,12), spot(8,12,315)],
     [obs(-12,6,2,4), obs(12,6,2,4), obs(-5,6,2,4), obs(5,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-6,-2,1,1,"cone"), obs(6,-2,1,1,"cone"),
      obs(-3,2,1,1,"bollard"), obs(3,2,1,1,"bollard")],
     0,-18,0, "snow","day"),
    (99, "Blind Spot",
     [spot(-8,12), spot(0,12,90), spot(8,12)],
     [obs(-4,-6,2,4), obs(4,-2,2,4), obs(-4,2,2,4), obs(4,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,8,1,1,"bollard"), obs(2,8,1,1,"bollard"),
      obs(-2,-4,1,1,"cone"), obs(2,-4,1,1,"cone")],
     0,-18,0, "rain","evening"),
    (100, "Tight Squeeze",
     [spot(-6,12), spot(6,12)],
     [obs(-2,-10,1,16,"wall"), obs(2,-10,1,16,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,0,2,4), obs(4,4,2,4),
      obs(-3,8,1,1,"bollard"), obs(3,8,1,1,"bollard"),
      obs(0,-6,1,1,"cone"), obs(0,2,1,1,"cone")],
     0,-18,0, "fog","night"),
    (101, "Cross Park",
     [spot(-10,10,90), spot(-4,10,90), spot(4,10,90), spot(10,10,90)],
     [obs(-7,5,2,4), obs(7,5,2,4), obs(0,5,2,4),
      obs(-10,14,8,1,"wall"), obs(-2,14,8,1,"wall"),
      obs(6,14,8,1,"wall"), obs(14,14,1,8,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard")],
     0,-18,0, "snow","night"),
    (102, "Spiral In",
     [spot(-8,12), spot(8,12)],
     [obs(-4,-8,1,10,"wall"), obs(4,-4,1,10,"wall"),
      obs(-4,0,1,10,"wall"), obs(4,4,1,10,"wall"),
      obs(-8,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,8,1,1,"bollard"), obs(2,8,1,1,"bollard"),
      obs(-2,-4,1,1,"cone"), obs(2,0,1,1,"cone")],
     0,-18,0, "snow","night"),
    (103, "Double Trouble",
     [spot(-8,12), spot(-3,12), spot(3,12), spot(8,12)],
     [obs(-5,6,2,4), obs(5,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-6,-4,1,1,"cone"), obs(6,-4,1,1,"cone"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard"), obs(0,-8,2,4)],
     0,-18,0, "rain","day"),
    (104, "Edge Runner",
     [spot(-10,12), spot(10,12)],
     [obs(-6,-4,1,12,"wall"), obs(6,-4,1,12,"wall"),
      obs(-10,16,8,1,"wall"), obs(10,16,8,1,"wall"),
      obs(-8,0,2,4), obs(8,4,2,4),
      obs(-4,6,1,1,"bollard"), obs(4,6,1,1,"bollard"),
      obs(-4,-2,1,1,"cone"), obs(4,2,1,1,"cone")],
     0,-18,0, "snow","night"),
    (105, "Pinpoint",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-2,-6,1,1,"bollard"), obs(2,-2,1,1,"bollard"),
      obs(-2,2,1,1,"bollard"), obs(2,6,1,1,"bollard"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,8,2,4), obs(4,8,2,4),
      obs(0,0,1,1,"cone"), obs(0,4,1,1,"cone")],
     0,-18,0, "snow","day"),
    (106, "Maze Master",
     [spot(-8,12), spot(0,12), spot(8,12)],
     [obs(-4,-8,1,10,"wall"), obs(4,-4,1,10,"wall"),
      obs(-4,0,1,10,"wall"), obs(4,4,1,10,"wall"),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,8,1,1,"cone"), obs(2,8,1,1,"cone")],
     0,-18,0, "rain","evening"),
    (107, "Gauntlet",
     [spot(-8,12), spot(-3,12), spot(3,12), spot(8,12)],
     [obs(-5,-6,2,4), obs(5,-2,2,4), obs(-5,2,2,4), obs(5,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard"),
      obs(-3,-4,1,1,"cone"), obs(3,4,1,1,"cone")],
     0,-18,0, "snow","day"),
    (108, "Needle Eye",
     [spot(-6,12), spot(6,12)],
     [obs(-2,-10,1,18,"wall"), obs(2,-10,1,18,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,-2,2,4), obs(4,2,2,4),
      obs(-1,4,1,1,"bollard"), obs(1,4,1,1,"bollard"),
      obs(-1,8,1,1,"cone"), obs(1,8,1,1,"cone")],
     0,-18,0, "snow","night"),
    (109, "Switchback",
     [spot(-8,12,45), spot(8,12,315)],
     [obs(-4,-6,1,8,"barrier"), obs(4,-2,1,8,"barrier"),
      obs(-4,2,1,8,"barrier"), obs(4,6,1,8,"barrier"),
      obs(-8,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-2,8,1,1,"bollard"), obs(2,8,1,1,"bollard"),
      obs(0,-4,2,4), obs(0,4,2,4)],
     0,-18,0, "fog","night"),
    (110, "Death Valley",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-5,-2,1,1,"cone"), obs(5,-2,1,1,"cone"),
      obs(-3,2,1,1,"bollard"), obs(3,2,1,1,"bollard"), obs(0,-6,2,4)],
     0,-18,0, "snow","day"),
    (111, "Iron Will",
     [spot(-8,12,90), spot(-3,12,90), spot(3,12,90), spot(8,12,90)],
     [obs(-5,6,2,4), obs(5,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-6,-4,1,1,"cone"), obs(6,-4,1,1,"cone"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard"),
      obs(0,-8,2,4), obs(-4,2,2,4)],
     0,-18,0, "rain","evening"),
    (112, "Last Stand",
     [spot(-6,12), spot(0,12), spot(6,12)],
     [obs(-2,-8,1,14,"wall"), obs(2,-8,1,14,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,-2,2,4), obs(4,2,2,4), obs(0,6,2,4),
      obs(-1,8,1,1,"bollard"), obs(1,8,1,1,"bollard")],
     0,-18,0, "snow","night"),
    (113, "Final Frontier",
     [spot(-10,10,45), spot(-4,10), spot(4,10), spot(10,10,315)],
     [obs(-7,5,2,4), obs(7,5,2,4), obs(0,5,2,4),
      obs(-10,14,8,1,"wall"), obs(-2,14,8,1,"wall"),
      obs(6,14,8,1,"wall"), obs(14,14,1,8,"wall"),
      obs(-5,-4,1,1,"cone"), obs(5,-4,1,1,"cone"),
      obs(-3,-2,1,1,"bollard"), obs(3,-2,1,1,"bollard"), obs(0,0,2,4)],
     0,-18,0, "snow","day"),
    (114, "Ultimate Park",
     [spot(-8,12), spot(-3,12), spot(3,12), spot(8,12)],
     [obs(-5,6,2,4), obs(5,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-6,-6,1,1,"cone"), obs(6,-6,1,1,"cone"),
      obs(-3,-2,1,1,"bollard"), obs(3,-2,1,1,"bollard"),
      obs(-4,2,2,4), obs(4,2,2,4)],
     0,-18,0, "rain","day"),
    (115, "The Impossible",
     [spot(-6,12,45), spot(0,12), spot(6,12,315)],
     [obs(-2,-8,1,16,"wall"), obs(2,-8,1,16,"wall"),
      obs(-6,16,8,1,"wall"), obs(6,16,8,1,"wall"),
      obs(-4,-4,2,4), obs(4,0,2,4), obs(-4,4,2,4),
      obs(-1,6,1,1,"bollard"), obs(1,6,1,1,"bollard"), obs(0,-2,1,1,"cone")],
     0,-18,0, "rain","night"),
    (116, "Legend",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-6,-4,1,1,"cone"), obs(6,-4,1,1,"cone"),
      obs(-3,0,1,1,"bollard"), obs(3,0,1,1,"bollard"),
      obs(0,-8,2,4), obs(-4,2,1,1,"cone")],
     0,-18,0, "snow","day"),
    (117, "Grand Master",
     [spot(-8,12,45), spot(-3,12), spot(3,12), spot(8,12,315)],
     [obs(-5,6,2,4), obs(5,6,2,4), obs(0,6,2,4),
      obs(-8,16,8,1,"wall"), obs(0,16,8,1,"wall"), obs(8,16,8,1,"wall"),
      obs(-6,-6,1,1,"cone"), obs(6,-6,1,1,"cone"),
      obs(-3,-2,1,1,"bollard"), obs(3,-2,1,1,"bollard"),
      obs(-4,2,2,4), obs(4,2,2,4), obs(0,-4,1,1,"cone")],
     0,-18,0, "rain","evening"),
    (118, "Parking God",
     [spot(-10,12,90), spot(-4,12,90), spot(4,12,90), spot(10,12,90)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-6,-6,1,1,"cone"), obs(6,-6,1,1,"cone"),
      obs(-3,-2,1,1,"bollard"), obs(3,-2,1,1,"bollard"),
      obs(-4,2,2,4), obs(4,2,2,4)],
     0,-18,0, "snow","night"),
    (119, "Infinity",
     [spot(-10,12), spot(-4,12), spot(4,12), spot(10,12)],
     [obs(-7,6,2,4), obs(7,6,2,4), obs(0,6,2,4),
      obs(-10,16,8,1,"wall"), obs(-2,16,8,1,"wall"),
      obs(6,16,8,1,"wall"), obs(14,16,1,8,"wall"),
      obs(-6,-6,1,1,"cone"), obs(6,-6,1,1,"cone"),
      obs(-3,-2,1,1,"bollard"), obs(3,-2,1,1,"bollard"),
      obs(-4,2,2,4), obs(4,2,2,4), obs(0,-8,1,1,"cone")],
     0,-18,0, "snow","night"),
]

for (lid, name, spots, obstacles, spx, spz, spr, w, tod) in s5:
    tl = max(35, 55 - (lid - 96))
    bonus = 60 + (lid - 96) * 2
    st = [200 + (lid-96)*8, 400 + (lid-96)*15, 600 + (lid-96)*20]
    levels.append(mk(lid, name, tl, st, bonus, spx, spz, spr, spots, obstacles, w, tod))

# ============================================================
# Write output
# ============================================================
output_path = r"d:\ParkingFrenzyGodot\data\levels.json"
with open(output_path, "w", encoding="utf-8") as f:
    json.dump(levels, f, indent=2, ensure_ascii=False)

print(f"Generated {len(levels)} levels successfully!")
with open(output_path, "r", encoding="utf-8") as f:
    data = json.load(f)
print(f"Validation: {len(data)} levels parsed OK")
ids = [l["id"] for l in data]
assert ids == list(range(len(data))), "ID mismatch!"
print(f"All IDs sequential 0-{len(data)-1}")
for l in data:
    assert "spawn" in l and "spots" in l and "obstacles" in l
    assert "weather" in l and "time_of_day" in l
print("All required fields present!")
