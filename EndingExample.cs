using System;

// Standalone model of the participant's local ending flow.
public sealed class EndingExample
{
    public enum Phase { Playing, WaitingForVideo, Watching, Lobby }
    public Phase Current { get; private set; }
    public bool HostLeft { get; private set; }

    public void BeginRound() { Current = Phase.Playing; HostLeft = false; }
    public void MatchEnded() {
        if (Current == Phase.Playing) Current = Phase.WaitingForVideo;
    }
    public void Disconnected() {
        HostLeft = true;
        if (Current == Phase.Playing) Current = Phase.Lobby;
    }
    public void VideoStarted() {
        if (Current == Phase.WaitingForVideo) Current = Phase.Watching;
    }
    public void VideoFinished() {
        if (Current == Phase.Watching) Current = Phase.Lobby;
    }
    private void Expect(Phase expected) {
        if (Current != expected) throw new InvalidOperationException(Current.ToString());
    }

    public static void Main() {
        var client = new EndingExample();
        foreach (bool early in new[] { true, false }) {
            client.BeginRound();
            if (client.HostLeft) throw new InvalidOperationException("Stale disconnect");
            client.MatchEnded();
            if (early) client.Disconnected();
            client.Expect(Phase.WaitingForVideo);
            client.VideoStarted();
            if (!early) client.Disconnected();
            client.Expect(Phase.Watching);
            client.VideoFinished();
            client.Expect(Phase.Lobby);
            Console.WriteLine(early ? "PASS: before playback" : "PASS: during replay");
        }
    }
}
