with open("res/day4.txt") as f:
  barcodes = f.read().splitlines()

def min_instrs(barcode):
  for i in range(1, len(barcode) + 1):
    instrs = list(barcode[:i])
    found = True
    for j in range(i, len(barcode), i):
      for (ix, instr), target in zip(enumerate(instrs), barcode[j:j+i]):
        if instr == "?": instrs[ix] = target
        elif instr != target and target != "?":
          found = False
          break
    if found: return i

# Part 1
print(sum(min_instrs(b) for b in barcodes))
# Part 2
print(min_instrs("".join(barcodes)))