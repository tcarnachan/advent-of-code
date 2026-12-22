from collections import defaultdict, deque
from itertools import product

with open("inputs/day22.txt") as f:
  bricks = [
    tuple(tuple(int(c) for c in coord.split(','))
          for coord in line.split('~'))
    for line in f.readlines()
  ]

# Verify all bricks are in a straight line
assert all(sum(x != y for x, y in zip(*b)) <= 1 for b in bricks)

def get_cells(brick):
  return product(*[range(min(c1, c2), max(c1, c2) + 1)
                   for c1, c2 in zip(*brick)])

settled, unsettled = set(), []
occupied_by = {}
for ix, brick in enumerate(bricks):
  for pos in get_cells(brick):
    occupied_by[pos] = ix
  if brick[0][2] == 1 or brick[1][2] == 1:
    settled.add(ix)
  else:
    unsettled.append(ix)

unsettled.sort(key = lambda i: min(bricks[i][0][2], bricks[i][1][2]))
falling: deque[int] = deque(unsettled)

def move_brick(ix, old_pos, new_pos):
  for cell in get_cells(old_pos):
    occupied_by.pop(cell)
  for cell in get_cells(new_pos):
    occupied_by[cell] = ix
  bricks[ix] = new_pos

supported_by, supporting = defaultdict(set), defaultdict(set)
while falling:
  curr = falling.popleft()
  brick = bricks[curr]

  # Try moving it down one
  x1, y1, z1 = brick[0]
  x2, y2, z2 = brick[1]
  z1, z2 = z1 - 1, z2 - 1
  new_pos = ((x1, y1, z1), (x2, y2, z2))
  # If we've hit another brick
  for cell in get_cells(new_pos):
    if cell in occupied_by and occupied_by[cell] != curr:
      other = occupied_by[cell]
      assert other in settled
      settled.add(curr)
      supported_by[curr].add(other)
      supporting[other].add(curr)
  if curr in settled: continue
  # Otherwise, check if we hit the floor
  if min(z1, z2) == 1:
    settled.add(curr)
    move_brick(curr, brick, new_pos)
    continue
  # Otherwise, move down and add back to queue
  move_brick(curr, brick, new_pos)
  falling.append(curr)

# Part 1: If every brick this brick is supporting is supported by at least 1
# other brick, then this brick can be disintegrated
count = 0
for i in range(len(bricks)):
  if all(len(supported_by[b]) != 1 for b in supporting[i]):
    count += 1
print(count)

# Part 2
def causes_falls(brick):
  disintegrated = { brick }
  to_check = deque(supporting[brick])

  while to_check:
    curr = to_check.popleft()
    if curr in disintegrated: continue
    if supported_by[curr].issubset(disintegrated):
      disintegrated.add(curr)
      to_check.extend(supporting[curr])

  return len(disintegrated) - 1

print(sum([causes_falls(b) for b in range(len(bricks))]))