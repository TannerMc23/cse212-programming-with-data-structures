using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue Low (priority 1), High (priority 5), Mid (priority 3) and check the 
    // contents of the queue without dequeuing anything.
    // Expected Result: [Low (Pri:1), High (Pri:5), Mid (Pri:3)]. Items stay in the order added, 
    // regardless of priority (Requirement 1).
    // Defect(s) Found: No defect found. This test PASSED before and after the fixes. Enqueue 
    // already adds to the back of the queue.
    public void TestPriorityQueue_EnqueueAddsToBack()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Low", 1);
        priorityQueue.Enqueue("High", 5);
        priorityQueue.Enqueue("Mid", 3);

        Assert.AreEqual("[Low (Pri:1), High (Pri:5), Mid (Pri:3)]", priorityQueue.ToString());
    }

    [TestMethod]
    // Scenario: Enqueue Low (priority 1), High (priority 5), Mid (priority 3), then dequeue 
    // three times. The highest priority is in the middle of the queue.
    // Expected Result: High, Mid, Low (highest priority first, Requirement 2).
    // Defect(s) Found: FAILED before the fix. The first dequeue returned High (correct), but the 
    // second dequeue returned High again instead of Mid. Dequeue never removed the item from the 
    // list, so the same item kept coming back. Fixed by adding _queue.RemoveAt(highPriorityIndex).
    public void TestPriorityQueue_HighestPriorityFirst()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Low", 1);
        priorityQueue.Enqueue("High", 5);
        priorityQueue.Enqueue("Mid", 3);

        Assert.AreEqual("High", priorityQueue.Dequeue());
        Assert.AreEqual("Mid", priorityQueue.Dequeue());
        Assert.AreEqual("Low", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue A (priority 1), B (priority 2), C (priority 9), so the highest 
    // priority item is at the very back of the queue. Dequeue once.
    // Expected Result: C (Requirement 2).
    // Defect(s) Found: FAILED before the fix. Dequeue returned B instead of C. The search loop used 
    // index < _queue.Count - 1, so it never examined the last item in the queue. Fixed by 
    // changing the loop condition to index < _queue.Count.
    public void TestPriorityQueue_HighestPriorityAtBack()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 1);
        priorityQueue.Enqueue("B", 2);
        priorityQueue.Enqueue("C", 9);

        Assert.AreEqual("C", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue A (priority 1), B (priority 5), C (priority 5), D (priority 2). B and C tie 
    // for the highest priority. Dequeue four times.
    // Expected Result: B, C, D, A. B comes out before C because it is closer to the front 
    // (FIFO among ties, Requirement 3).
    // Defect(s) Found: FAILED before the fix. Dequeue returned C instead of B. The comparison used 
    // >= so a later item with an equal priority replaced the earlier one. Fixed by changing >= to >.
    public void TestPriorityQueue_TiesRemovedInFifoOrder()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 1);
        priorityQueue.Enqueue("B", 5);
        priorityQueue.Enqueue("C", 5);
        priorityQueue.Enqueue("D", 2);

        Assert.AreEqual("B", priorityQueue.Dequeue());
        Assert.AreEqual("C", priorityQueue.Dequeue());
        Assert.AreEqual("D", priorityQueue.Dequeue());
        Assert.AreEqual("A", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Try to dequeue from a queue that has never had anything added.
    // Expected Result: InvalidOperationException with the message "The queue is empty." 
    // (Requirement 4).
    // Defect(s) Found: No defect found. This test PASSED before and after the fixes. Dequeue 
    // already throws the correct exception type and message when the list is empty.
    public void TestPriorityQueue_EmptyQueue()
    {
        var priorityQueue = new PriorityQueue();

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail(
                 string.Format("Unexpected exception of type {0} caught: {1}",
                                e.GetType(), e.Message)
            );
        }
    }

    [TestMethod]
    // Scenario: Enqueue one item (X, priority 1), dequeue it, then try to dequeue again from the 
    // now-empty queue.
    // Expected Result: The first dequeue returns X. The second throws InvalidOperationException 
    // with the message "The queue is empty." (Requirements 2 and 4).
    // Defect(s) Found: FAILED before the fix. The second dequeue returned X again instead of 
    // throwing, because Dequeue never removed the item and the queue never became empty. Same root 
    // cause as the missing RemoveAt defect. Fixed by adding _queue.RemoveAt(highPriorityIndex).
    public void TestPriorityQueue_EmptyAfterDequeuingEverything()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("X", 1);

        Assert.AreEqual("X", priorityQueue.Dequeue());

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail(
                 string.Format("Unexpected exception of type {0} caught: {1}",
                                e.GetType(), e.Message)
            );
        }
    }
}