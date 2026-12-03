import argparse
import time
import socket
from concurrent.futures import ThreadPoolExecutor
from pythonping import ping

#py monitor.py -m Monitor -d1 8.8.8.8 -d2 1.1.1.1 -d3 9.9.9.9 -s 192.168.1.12 -t 200 -l 1


HOST = "127.0.0.1"
PORT = 25001

def main():
    # Parser config
    parser = argparse.ArgumentParser(description="Ping monitor")
    parser.add_argument("-m", "--mode", type=str, required=True, help="Check or Monitor")
    parser.add_argument("-d1", "--destination1", type=str, required=True, help="Destination host")
    parser.add_argument("-d2", "--destination2", type=str, required=True, help="Destination host")
    parser.add_argument("-d3", "--destination3", type=str, required=True, help="Destination host")
    parser.add_argument("-s", "--source", type=str, required=False, help="source ip")
    parser.add_argument("-t", "--timeout", type=float, required=True, help="Timeout in ms")
    parser.add_argument("-l", "--link", type=int, required=True, help="0 - unified, 1 - main, 2 - backup")

    args = parser.parse_args()

    # Variables
    destinations = [args.destination1, args.destination2, args.destination3]
    if args.source:
        source = "".join(c for c in args.source if c.isdigit() or c == '.') #fix for data collected from system
    mode = args.mode
    link = args.link
    if(link == 1):
        linkcode = 'M'
    elif link == 2:
        linkcode = 'B'
    else:
        linkcode = 'U'
    timeout = args.timeout #in ms
    id = 0
    def ping_single_host(dest):
        try:
            if args.source:
                response_list = ping(dest, count=1, timeout=timeout/1000, source=source)
            else:
                response_list = ping(dest, count=1, timeout=timeout/1000)
            if response_list.success():
                return response_list.rtt_avg_ms
        except Exception:
            pass
        return None

    failcount = 0
    with ThreadPoolExecutor(max_workers=3) as executor:
        while True:
            try:
                with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
                    failcount = 0
                    if (mode == "Monitor"):
                        s.settimeout(3)
                        s.connect((HOST, PORT))
                    while True:
                        loop_start = time.perf_counter()
                        # Simultaneous pinging
                        futures = [executor.submit(ping_single_host, dest) for dest in destinations]
                        results = [f.result() for f in futures]


                        success_delays = [r for r in results if r is not None]

                        # Ping responses analysis
                        if len(success_delays) > 0: #at least 1 response
                            connection = 1
                            round_delay = min(success_delays) #minimum delay
                        else:
                            # No responses
                            connection = 0
                            round_delay = timeout

                        if mode == "Check":
                            if id <= 9:
                                if connection == 1:
                                   return
                            else:
                                print("No internet connection.")
                                return

                        elif mode == "Monitor":
                            message = f"{linkcode}{id},{round_delay},{connection}\n"
                            s.sendall(message.encode("utf-8"))
                        id+=1
                            # time between pings
                        elapsed = time.perf_counter() - loop_start
                        sleep_time = max(0.0, timeout/1000 - elapsed)
                        if sleep_time > 0:
                            time.sleep(sleep_time)


            except KeyboardInterrupt:
                print("\nProgram stopped by user.")
                return
            except (socket.timeout, socket.error, Exception) as e:
                print("\nConnection with port lost - reconnecting")
                time.sleep(timeout/1000*3)
                failcount += 1
                if failcount == 3:
                    return


if __name__ == "__main__":
    main()
