PAC-MAN, SEPARATED OBJECTS (FBX)

IMPORT
Unzip, then drag the PacMan_Separated folder into your Project window (under Assets).
Drag any FBX into the scene. The colours are stored in the FBX files.

CONTENTS
Characters/  PacMan, Ghost_Blinky, Ghost_Inky, Ghost_Clyde (ghost eyes are a child object)
Pickups/     Pellet (the level uses 45 copies)
Walls/       7 wall pieces + GhostHouse_Door
Level/       PacMan_Level_Assembled (everything in its original position; 60 objects)

PIVOTS AND SCALE
- Pivots are centred left-right and front-back. Height is shared: put any piece at Y = 0
  and it sits at its original height.
- Characters face +Z (forward) at zero rotation.
- Original model scale: Pac-Man is about 2.7 units across, the maze about 34 x 36.

GOOD TO KNOW
- Colours: the source referenced a pacman.mtl that was not in the pack, so these are
  arcade-style colours chosen for this export, including which ghost is which.
- No colliders, rigs or animations. For walls, add a Mesh Collider (leave Convex off).
  For pellets, a Sphere Collider with Is Trigger on.
- Pellet spacing is uneven (about 3.1 to 3.5 units), so don't assume an exact grid.
- To edit materials: select an FBX > Materials tab > Extract Materials.
- Left out: internal_ground_ao_texture.jpeg, a baked floor-shadow image, not an object.
