import re, argparse, csv, sys
from datetime import datetime

LINE = re.compile(r'^(?P<ts>\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z)\s+(?P<level>[A-Z]+)\s+(?P<comp>\w+)\s+-\s+(?P<msg>.*)$')

def parse_line(line):
    m = LINE.match(line.strip())
    if not m: return None
    d = m.groupdict()
    d['ts'] = datetime.fromisoformat(d['ts'].replace('Z','+00:00'))
    return d

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('logfile')
    ap.add_argument('--out', default='parsed.csv')
    args = ap.parse_args()

    rows = []
    with open(args.logfile, 'r', encoding='utf-8') as f:
        for ln in f:
            p = parse_line(ln)
            if p: rows.append(p)

    with open(args.out, 'w', newline='', encoding='utf-8') as f:
        w = csv.DictWriter(f, fieldnames=['ts','level','comp','msg'])
        w.writeheader()
        for r in rows:
            r = dict(r)
            r['ts'] = r['ts'].isoformat()
            w.writerow(r)

    print(f'wrote {len(rows)} rows to {args.out}')

if __name__ == '__main__':
    main()
