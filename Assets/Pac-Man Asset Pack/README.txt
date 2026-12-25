BIG MAZE (FBX)

IMPORT
Unzip, then drag the PacMan_BigMaze folder into your Project window (under Assets).
Drag Level/PacMan_BigMaze_Level into the scene and set its position to 0, 0, 0.

CONTENTS
Level/       the assembled maze: every wall, pellet and character is its own object
Walls/       37 wall pieces + GhostHouse_Door, one FBX each
Pickups/     Pellet (271 in the level) and PowerPellet (4)
Characters/  PacMan, Ghost_Blinky, Ghost_Inky, Ghost_Clyde
maze_layout.txt  the grid, for movement code

GRID
27 columns x 28 rows, cell size 3.3 units.
For column c (0-26, left to right) and row r (0-27, top to bottom):
    X = (c - 13) * 3.3        Z = (13.5 - r) * 3.3
    #  wall            .  pellet          o  power pellet
    -  ghost door      H  ghost house     space  open floor
The side tunnels are on row 14 (Z = -1.65). To wrap, move from one side edge to the other.

PIVOTS
Each piece's pivot is centred left-right and front-back; Y = 0 is the shared ground level.

COLLIDERS (none included)
Walls and door: Mesh Collider with Convex off (a box or convex collider would fill in
the hollow shapes). Pellets: Sphere Collider with Is Trigger on.
