AR MAZE (FBX)

IMPORT
Unzip, then drag the PacMan_ARMaze folder into your Project window (under Assets).
Use Level/PacMan_ARMaze_Level in place of the bigger maze. To resize it for AR,
change all three Scale values on its root object by the same amount.

CONTENTS
Level/       the assembled maze: every wall, pellet and character is its own object
Walls/       24 wall pieces + GhostHouse_Door, one FBX each
Pickups/     Pellet (164 in the level, no power pellets)
Characters/  PacMan, Ghost_Blinky, Ghost_Inky, Ghost_Clyde
maze_layout.txt  the grid, for movement code

GRID
21 columns x 21 rows, cell size 3.3 units (before your own scaling).
For column c (0-20, left to right) and row r (0-20, top to bottom):
    X = (c - 10) * 3.3        Z = (10 - r) * 3.3
    #  wall      .  pellet      -  ghost door      H  ghost house      space  open floor
The side tunnels are on row 10 (Z = 0).
Movement code written for the bigger maze needs these new numbers.

PIVOTS
Each piece's pivot is centred left-right and front-back; Y = 0 is the shared ground level.

COLLIDERS (none included)
Walls and door: Mesh Collider with Convex off. Pellets: Sphere Collider with Is Trigger on.
