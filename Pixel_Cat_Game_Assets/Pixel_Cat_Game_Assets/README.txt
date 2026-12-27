PIXEL CAT GAME ASSETS
=====================

These are quick placeholder crops made from the generated concept sheet.
Because the source was a labeled concept sheet (not a true sprite atlas),
some crops may include small remnants of panel edges or labels. Check each
sprite in Unity and adjust Sprite Editor rectangles if needed.

Unity import:
1. Copy the Sprites folder into your Unity project's Assets folder.
2. Select each PNG and set Texture Type = Sprite (2D and UI).
3. For cat_walk1/2/3, set Filter Mode = Point (no filter) for crisp pixels.
4. Set Compression = None if available.
5. For the walking animation, select cat_walk1, cat_walk2, cat_walk3 in order
   and drag them into the Scene or Animation window to create a Walk clip.
6. Use the cat_idle1.png as the initial Player sprite.

Important:
These are visual placeholder assets. Add Rigidbody2D and Collider2D in Unity;
the PNG files do not contain physics components or animation controllers.
