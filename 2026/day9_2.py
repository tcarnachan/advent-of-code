from dataclasses import dataclass
from typing import TypeAlias

with open("res/day9.txt") as f:
  grid = [list(row) for row in f.read().split()]

"""
Parse input
"""
Vector2: TypeAlias = tuple[int, int]

@dataclass
class Cell:
  conns: set[Vector2]     # Connections
  pos_conns: set[Vector2] # Possible connections

UP, LEFT, DOWN, RIGHT = (-1, 0), (0, -1), (1, 0), (0, 1)
trace_to_dir = { '|': { UP, DOWN }, '-': { LEFT, RIGHT },
                 'F': { DOWN, RIGHT}, '7': { LEFT, DOWN },
                  'L': { UP, RIGHT }, 'J': { UP, LEFT } }

# Fill in undamaged traces and get damaged traces
cells: dict[Vector2, Cell] = dict()
damaged_traces: set[Vector2] = set()
for r_ix, row in enumerate(grid):
  for c_ix, trace in enumerate(row):
    if trace == '.': damaged_traces.add((r_ix, c_ix))

    if trace in trace_to_dir:
      conns = set()
      for dr, dc in trace_to_dir[trace]:
        conns.add((r_ix + dr, c_ix + dc))
      cells[(r_ix, c_ix)] = Cell(conns, set())
# Fill in damaged traces
for r, c in damaged_traces:
  conns, pos_conns = set(), set()
  for dr, dc in [UP, LEFT, DOWN, RIGHT]:
    neighbour = (r + dr, c + dc)
    if neighbour in damaged_traces:
      pos_conns.add(neighbour)
    elif neighbour in cells and (r, c) in cells[neighbour].conns:
      conns.add(neighbour)
  cells[(r, c)] = Cell(conns, pos_conns)

"""
Part 1
"""
def deduce(cells: dict[Vector2, Cell], to_check: set[Vector2]):
  changed = set(to_check)
  while to_check:
    coord = to_check.pop()
    cell = cells[coord]
    if not cell.pos_conns: continue

    if len(cell.conns) == 2:
      for neighbour in cell.pos_conns:
        cells[neighbour].pos_conns.remove(coord)
        to_check.add(neighbour)
        changed.add(neighbour)
      cell.pos_conns.clear()
    elif len(cell.conns) + len(cell.pos_conns) == 2:
      cell.conns |= cell.pos_conns
      for neighbour in cell.pos_conns:
        neighbour_cell = cells[neighbour]
        neighbour_cell.pos_conns.remove(coord)
        neighbour_cell.conns.add(coord)
        to_check.add(neighbour)
        changed.add(neighbour)
      cell.pos_conns.clear()
  return changed

print_times = { frozenset(trace_to_dir[k]): v
               for k, v in zip("|-F7LJ", [2, 3, 5, 7, 11, 13]) }
def calc_time(cells: dict[Vector2, Cell]):
  total = 0
  for coord, cell in cells.items():
    if len(cell.conns) != 2: continue

    deltas = set()
    for nr, nc in cell.conns:
      deltas.add((nr - coord[0], nc - coord[1]))
    total += print_times[frozenset(deltas)] * (1 + coord[0] + 1000 * coord[1])
  return total

deduce(cells, set(cells.keys()))
print(calc_time(cells))

"""
Part 2
"""
def find_closed_loop(cells: dict[Vector2, Cell], to_check: set[Vector2]):
  seen = set()
  for start in to_check:
    if start in seen or len(cells[start].conns) != 2: continue
    seen.add(start)
    length = 1
    curr = start
    next_coord = next(iter(cells[start].conns))
    while len(cells[next_coord].conns) == 2:
      if next_coord == start:
        return True, length
      seen.add(next_coord)
      length += 1
      curr, next_coord = next_coord, (cells[next_coord].conns - { curr }).pop()
  return False, -1

"""
Extend deduction by:
  For each cell with exactly 2 possible connections, for each
  connection, set this connection and deduce, if it forms a closed
  loop or reaches a contradiction (e.g. len(conns | pos_conns) < 2),
  then it must use the other connection. Then deduce again and repeat.
"""
# From a cell with 2 possible connections, connect to one of them
def connect_from2(cells: dict[Vector2, Cell], from_coord: Vector2, to_coord: Vector2):
  from_cell, to_cell = cells[from_coord], cells[to_coord]
  # Make the connection
  from_cell.pos_conns.remove(to_coord)
  from_cell.conns.add(to_coord)
  to_cell.pos_conns.remove(from_coord)
  to_cell.conns.add(from_coord)
  other_coord = from_cell.pos_conns.pop()
  cells[other_coord].pos_conns.remove(from_coord)

  changed = deduce(cells, { from_coord, to_coord, other_coord })
  changed_cells = [cells[c] for c in changed]
  # See if we've reached an invalid state
  formed_loop, length = find_closed_loop(cells, changed)
  if (any(len(c.pos_conns) + len(c.conns) < 2 for c in changed_cells)
      or formed_loop and length != len(cells)):
    return None
  return cells

solved = { k: v for k, v in cells.items() if len(v.conns) == 2 }
unsolved = { k: v for k, v in cells.items() if k not in solved }
def copy_cells() -> dict[Vector2, Cell]:
  return solved | { k: Cell(set(c.conns), set(c.pos_conns))
                   for k, c in unsolved.items() }

while unsolved:
  for coord, cell in unsolved.items():
    if len(cell.pos_conns) != 2: continue
    n1, n2 = cell.pos_conns

    # Try connecting to n1, if invalid then deduce n2 connection
    if connect_from2(copy_cells(), coord, n1) is None:
      connect_from2(solved | unsolved, coord, n2)
    # Otherwise, check if connecting to n2 is invalid
    elif connect_from2(copy_cells(), coord, n2) is None:
      connect_from2(solved | unsolved, coord, n1)

  solved |= { k: v for k, v in unsolved.items() if len(v.conns) == 2 }
  unsolved = { k: v for k, v in unsolved.items() if k not in solved }
print(calc_time(cells))