import argparse, pandas as pd, matplotlib.pyplot as plt

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('csv')
    ap.add_argument('--out', default='trends.png')
    args = ap.parse_args()

    df = pd.read_csv(args.csv, parse_dates=['ts'])
    df['day'] = df['ts'].dt.date
    daily = df.groupby(['day','level']).size().unstack(fill_value=0)

    ax = daily.plot(kind='line', figsize=(8,4))
    ax.set_title('Log Volume by Level (Daily)')
    ax.set_xlabel('Day'); ax.set_ylabel('Count')
    plt.tight_layout()
    plt.savefig(args.out)
    print(f'Saved {args.out}')

if __name__ == '__main__':
    main()
