from collections import defaultdict, deque
from itertools import product

with open("inputs/day22.txt") as f:
  bricks = []
  for line in f:
    end1, end2 = ([int(c) for c in coord.split(',')]
                  for coord in line.split('~'))
    bricks.append((tuple(map(min, end1, end2)), tuple(map(max, end1, end2))))

supported_by, supporting = {}, defaultdict(set)
heightmap = defaultdict(lambda: (0, None))

falling = sorted(range(len(bricks)), key = lambda i: bricks[i][0][2])
for curr in falling:
  (x1, y1, z1), (x2, y2, z2) = bricks[curr]
  coords = list(product(range(x1, x2 + 1), range(y1, y2 + 1)))

  highest_point = 0
  hits = set()
  for coord in coords:
    h, cell = heightmap[coord]
    if h > highest_point:
      hits = { cell }
      highest_point = h
    elif h == highest_point:
      hits.add(cell)

  supported_by[curr] = hits
  for other in hits:
    supporting[other].add(curr)

  height = z2 - z1 + 1 + highest_point
  heightmap.update({ c: (height, curr) for c in coords })

def causes_falls(brick):
  disintegrated = { brick }
  to_check = deque(supporting[brick])

  while to_check:
    curr = to_check.popleft()
    if curr in disintegrated: continue
    if supported_by[curr] <= disintegrated:
      disintegrated.add(curr)
      to_check.extend(supporting[curr])

  return len(disintegrated) - 1

falls = [causes_falls(i) for i in range(len(bricks))]
print(falls.count(0)) # Part 1
print(sum(falls)) # Part 2