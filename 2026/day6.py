from collections import defaultdict

with open("res/day6.txt") as f:
  connected = defaultdict(list)
  for line in f.readlines():
    l1, tail = line.split("-")
    lights = [int(l) for l in tail.split(",")]
    connected[int(l1)].extend(lights)
    for l in lights:
      connected[l].append(int(l1))

corners, edges, inside = [], [], []
for k, v in connected.items():
  if len(v) == 2: corners.append(k)
  elif len(v) == 3: edges.append(k)
  else: inside.append(k)

length = len(edges) // 4 + 2

grid = [list('-' * length) for _ in range(length)]

placed = set()
def populate_top_edge():
  curr = grid[0][0]
  for i in range(0, length):
    grid[0][i] = curr
    placed.add(curr)
    targets = corners if i == length - 2 else edges
    matches = [e for e in connected[curr] if e not in placed and e in targets]
    if len(matches) > 0: curr = matches[0]

# WLOG, arbitrarily place corner in top-left
grid[0][0] = corners[0]
placed.add(corners[0])
# Populate top edge
populate_top_edge()
# Populate left edge
def transpose_grid():
  for x in range(length):
    for y in range(x + 1, length):
      grid[x][y], grid[y][x] = grid[y][x], grid[x][y]
transpose_grid()
populate_top_edge()
transpose_grid()

# Populate the rest
for row in range(1, length):
  for col in range(1, length):
    up = grid[row - 1][col]
    left = grid[row][col - 1]
    possible = set(connected[up]).intersection(connected[left]) - placed
    grid[row][col] = possible.pop()
    placed.add(grid[row][col])

# Part 1
print(grid[length // 2][length // 2])

# Part 2
targets = [1, 2, 3, 2026]
coords = dict()
for row_ix, row in enumerate(grid):
  for col_ix, elem in enumerate(row):
    if elem in targets:
      coords[elem] = (row_ix, col_ix)

"""
I found part 2 easier to do on paper than programatically.
I printed the coords dictionary then calculated the transformation:
  1. First, look at the directions of the lights with id 1 and 2:
    - my coords are (13, 36) and (31, 7), so a direction vector of (18, -29)
    - expected coords are (47, 30) and (29, 59), so a direction vector of (-18, 29)
  2. Guess that this is a 180° rotation (so multiply all coordinates by -1)
  3. Then choose one point (light with id 1) to find the translation:
    - (-13, -36) -> (47, 30) so I need to add (60, 66)
  4. Now I have the transformation (r, c) -> (60-r, 66-c), used the light with id 3 to verify
"""
r, c = coords[2026]
print(f"{60 - r},{66 - c}")