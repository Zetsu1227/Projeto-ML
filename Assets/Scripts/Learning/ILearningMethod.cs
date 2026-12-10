public interface ILearningMethod
{
    ActionType ChooseAction(State state);

    void Learn(
        State state,
        ActionType action,
        float reward,
        State nextState,
        bool episodeEnded
    );

    void DecayExploration();
}