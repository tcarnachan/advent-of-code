from dataclasses import dataclass
from enum import IntEnum
import math

with open("res/day9.txt") as f:
  grid = [list(row) for row in f.read().split()]

@dataclass
class Connection:
  direction: tuple[int, int]
  possible: str

class Direction(IntEnum):
  UP = 2
  LEFT = 3
  DOWN = 5
  RIGHT = 7

connections = {
  Direction.UP:    Connection((-1,  0), "|7F"),
  Direction.LEFT:  Connection(( 0, -1), "-FL"),
  Direction.DOWN:  Connection(( 1,  0), "|LJ"),
  Direction.RIGHT: Connection(( 0,  1), "-7J"),
}

trace_lookup = {
  Direction.UP * Direction.DOWN: "|",
  Direction.LEFT * Direction.RIGHT: "-",
  Direction.DOWN * Direction.RIGHT: "F",
  Direction.DOWN * Direction.LEFT: "7",
  Direction.UP * Direction.RIGHT: "L",
  Direction.UP * Direction.LEFT: "J",
}

def deduce(grid):
  for r_ix, row in enumerate(grid):
    for c_ix, trace in enumerate(row):
      if trace != '.': continue

      possible, connected = [], []
      for direction, conn in connections.items():
        dr, dc = conn.direction
        if 0 <= r_ix + dr < len(grid) and 0 <= c_ix + dc < len(row):
          neighbour = grid[r_ix + dr][c_ix + dc]
          if neighbour == '.': possible.append(direction)
          elif neighbour in conn.possible: connected.append(direction) 
      
      if len(connected) == 2:
        row[c_ix] = trace_lookup[math.prod(connected)]
      elif len(possible) + len(connected) == 2:
        row[c_ix] = trace_lookup[math.prod(possible + connected)]

time_lookup = { "|": 2, "-": 3, "F": 5, "7": 7, "L": 11, "J": 13 }
def calc_time(grid):
  time = 0
  for r_ix, row in enumerate(grid):
    for c_ix, elem in enumerate(row):
      time += time_lookup.get(elem, 0) * (1 + r_ix + 1000 * c_ix)
  return time

print_time = 0
while print_time != (print_time := calc_time(grid)):
  deduce(grid)
print(print_time)