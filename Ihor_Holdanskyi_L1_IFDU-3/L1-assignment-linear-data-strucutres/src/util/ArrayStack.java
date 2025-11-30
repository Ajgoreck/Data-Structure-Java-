package util;

import java.util.Arrays;

public class ArrayStack<E> implements Stack<E> {
    private static final int INITIAL_CAPACITY = 10;  // Renamed from 'capacity'
    private Object[] stackArray;  // Renamed from 'elements'
    private int currentSize;      // Renamed from 'size'

    public ArrayStack() {
        stackArray = new Object[INITIAL_CAPACITY];
        currentSize = 0;
    }

    @Override
    public void push(E item) {
        if (currentSize == stackArray.length) {
            expandCapacity();  // Renamed from 'resizeArray'
        }
        stackArray[currentSize++] = item;
    }

    @Override
    public E pop() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }
        E item = peek();
        stackArray[--currentSize] = null;  // Decrement first, then set to null
        return item;
    }

    @Override
    public E peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }
        return (E) stackArray[currentSize - 1];  // Return the top element
    }

    @Override
    public boolean isEmpty() {
        return currentSize == 0;
    }

    private void expandCapacity() {
        int newCapacity = stackArray.length * 2;  // Doubling array size
        stackArray = Arrays.copyOf(stackArray, newCapacity);
    }
}
