with open("res/day4.txt") as f:
  barcodes = f.read().splitlines()

def min_instrs(barcode):
  for step in range(1, len(barcode) + 1):
    if all(len(set(barcode[start::step]) - { "?" }) <= 1
           for start in range(step)):
      return step

# Part 1
print(sum(min_instrs(b) for b in barcodes))
# Part 2
print(min_instrs("".join(barcodes)))